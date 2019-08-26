using Neo4jClient;
using System.Collections.Generic;

namespace Neo4j
{
	public class NodeRel
	{
		public Node Node { get; set; }
		public Relationship Relationship { get; set; }
	}
}