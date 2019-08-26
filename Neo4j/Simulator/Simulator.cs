using Neo4jClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Neo4j
{
	public class Simulator
	{
		private List<Breaker> breakers = new List<Breaker>();
		private GraphClient graphClient;
		public Simulator(GraphClient graphClient)
		{
			this.graphClient = graphClient;
		}

		public List<Breaker> GetBreakers()
		{
			var tempBreakers = graphClient.Cypher.Match($"(element:Breaker)")
										.Return(element => element.As<Breaker>()).Results.ToList();
			return tempBreakers;
		}

	}
}
