using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RestApplication1.EFModel;
using RestApplication1.Model;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Xml.Linq;

namespace RestApplication1.Controllers
{
    [Authorize]
    [ApiController]
    public class TreeRestApiController : ControllerBase
    {

        private readonly TreeDbContext _context;
        private readonly IConfiguration _configuration;
        public TreeRestApiController(TreeDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        

        [HttpPost("api.user.tree.node.create")]
        public async Task<IActionResult> CreateNode([FromQuery] string treeName, [FromQuery] long? parentNodeId, [FromQuery] string nodeName)
        {

            if (parentNodeId.HasValue)
            {
                var parentExists = await _context.Nodes.AnyAsync(n => n.Id == parentNodeId && n.TreeName == treeName);
                if (!parentExists)
                    throw new SecureException("Parent node not found or belongs to another tree.");
            }

            var siblingExists = await _context.Nodes.AnyAsync(n => n.ParentId == parentNodeId &&
                                                               n.Name == nodeName && n.TreeName == treeName);

            if (siblingExists)
                throw new SecureException($"A sibling node with the name '{nodeName}' already exists in this tree branch.");

            var newNode = new Node
            {
                Name = nodeName,
                ParentId = parentNodeId,
                TreeName = treeName
            };

            _context.Nodes.Add(newNode);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Node created successfully", NodeId = newNode.Id });
        }

        [HttpPost("api.user.tree.node.delete")]
        public async Task<IActionResult> DeleteNode([FromQuery] long nodeId, CancellationToken ct)
        {
            var mainNodeDel = await _context.Nodes.FirstOrDefaultAsync(x => x.Id == nodeId, ct);

            if (mainNodeDel == null)
                throw new SecureException($"Cannot delete node with id '{nodeId}' - there is no such node");
            string mainNodeDelName = mainNodeDel.Name;

            var allNodesDel = await _context.Nodes.Where(n => n.TreeName == mainNodeDel.TreeName).ToListAsync(ct);

            int delNodesCnt = 1;
            // delete child nodes recursively
            void CollectForDeletion(long parentId)
            {
                var children = allNodesDel.Where(n => n.ParentId == parentId).ToList();
                foreach (var child in children)
                {
                    CollectForDeletion(child.Id);
                    delNodesCnt++;
                    _context.Nodes.Remove(child);
                }
            }

            CollectForDeletion(nodeId);
            _context.Nodes.Remove(mainNodeDel);

            await _context.SaveChangesAsync(ct);

            return Ok(new { Message = "Node with its descandents was deleted", MainNodeName = mainNodeDelName, DeletedNodesCnt = delNodesCnt });
        }


        [HttpPost("api.user.tree.node.rename")]
        public async Task<IActionResult> RenameNode([FromQuery] long nodeId, string newNodeName, CancellationToken ct)
        {
            var NodeToRename = await _context.Nodes.FirstOrDefaultAsync(x => x.Id == nodeId, ct);

            if (NodeToRename == null)
                throw new SecureException($"Cannot rename node with id '{nodeId}' - there is no such node");
            string NodeName = NodeToRename.Name;

            NodeToRename.Name = newNodeName;

            await _context.SaveChangesAsync(ct);

            return Ok(new { Message = "Node was renamed" });
        }

        [HttpPost("api.user.tree.get")]
        public async Task<ActionResult<MNode>> GetTree([FromQuery] string? treeName, CancellationToken ct)
        {
            // Fetch all nodes belonging to this tree
            var allNodes = await _context.Nodes.AsNoTracking().Where(n => n.TreeName == treeName).ToListAsync(ct);

            var rootEntity = allNodes.FirstOrDefault(n => n.ParentId == null);

            // "If your tree doesn't exist it will be created automatically"
            if (rootEntity == null)
            {
                rootEntity = new Node
                {
                    Name = "root"+treeName,
                    TreeName = treeName,
                    ParentId = null
                };

                _context.Nodes.Add(rootEntity);
                await _context.SaveChangesAsync(ct);

                // Return the newly created root as an MNode
                return Ok(new MNode { Id = rootEntity.Id, Name = rootEntity.Name, Children = new() });
            }

            // Get nodes hierarchy
            var result = MapToMNode(rootEntity, allNodes);

            return Ok(result);
        }

        private MNode MapToMNode(Node current, List<Node> allNodes)
        {
            return new MNode
            {
                Id = current.Id,
                Name = current.Name,
                Children = allNodes.Where(n => n.ParentId == current.Id)
                    .Select(n => MapToMNode(n, allNodes)).ToList()
            };
        }


    }
}
