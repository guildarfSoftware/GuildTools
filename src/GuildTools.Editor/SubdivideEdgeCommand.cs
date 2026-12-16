using GuildTools.Core.Models;
using GuildTools.Core.Services;

namespace GuildTools.Editor;

public sealed class SubdivideEdgeCommand : IEditorCommand
{
    private readonly WallGraph _graph;
    private readonly string _edgeId;
    private Point _position;
    private readonly IWallGraphService _wallGraph;
    private WallNode? _createdNode;

    public SubdivideEdgeCommand(WallGraph graph, string edgeId, Point position)
        : this(graph, edgeId, position, new WallGraphService()) { }

    public SubdivideEdgeCommand(WallGraph graph, string edgeId, Point position, IWallGraphService wallGraph)
    {
        _graph = graph ?? throw new ArgumentNullException(nameof(graph));
        _edgeId = edgeId ?? throw new ArgumentNullException(nameof(edgeId));
        _position = position;
        _wallGraph = wallGraph;
    }

    public void MoveTo(Point position)
    {
        _position = position;
        if (_createdNode != null)
            _createdNode.Position = position;
    }

    public void Execute()
    {
        if (_createdNode != null)
        {
            _createdNode.Position = _position;
            return;
        }

        _createdNode = _wallGraph.SubdivideEdge(_graph, _edgeId, _position);
    }

    public void Undo()
    {
        if (_createdNode == null)
            return;

        var splitEdge = _graph.Edges.FirstOrDefault(edge => edge.EndNodeId == _createdNode.Id);
        var secondEdge = _graph.Edges.FirstOrDefault(edge => edge.StartNodeId == _createdNode.Id);
        if (splitEdge == null || secondEdge == null)
            return;

        var originalEnd = secondEdge.EndNodeId;
        _graph.Edges.Remove(splitEdge);
        _graph.Edges.Remove(secondEdge);
        _graph.Nodes.Remove(_createdNode);
        _graph.Edges.Add(new WallEdge
        {
            Id = splitEdge.Id,
            StartNodeId = splitEdge.StartNodeId,
            EndNodeId = originalEnd
        });
        _createdNode = null;
    }
}
