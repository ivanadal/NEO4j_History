using Neo4jClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Neo4j
{
	class SimulatorFactory
	{
		ISimulate simulator;

		public SimulatorFactory(ISimulate simulator)
		{
			this.simulator = simulator;
		}
		public void Simulate()
		{
			DateTime startTime = new DateTime(2019, 2, 4, 11, 0, 24);
			var startTimeStr = ConvertDateTimeToString(startTime);

			var mRID = "b7bcc423-f252-494f-bcfc-b0a7db1ef0a6_PB";
			// simulator.RemoveNode(mRID, Type.Bay, "2019-10-28T11:00:24", startTimeStr);
			simulator.AddNewNode(mRID, Type.Bay, "mRID:'test'", startTimeStr);

			//SimulateRemoveRelationship(startTimeStr);
			//const int NUMBER_OF_DAYS = 272; // pola godine - januar:jul
			//const int NUMBER_OF_CHANGES = 100; // dnevno 100 promena
			//for (int i = 0; i < NUMBER_OF_DAYS; i++)
			//{
			//	startTime.AddDays(1);
			//	for (int j = 0; j < NUMBER_OF_CHANGES; j++)
			//	{

			//	}
			//}
		}
		public void SimulateRemoveRelationship(string deletionTime)
		{
			DateTime startTime = new DateTime(2019, 2, 3, 11, 0, 24);

			Node node1 = new Node();
			node1.mRID = "48f7be3a-e9ba-4adc-9aa2-58e8fe7d25ff_PB";
			node1.created = "2019-02-03T11:00:24";
			node1.type = Type.Breaker.ToString();

			Node node2 = new Node();
			node2.mRID = "042d64d4-8d58-46a9-9191-e8ecdd7711c5_PB";
			node2.created = "2019-10-28T11:00:24";
			node2.type = Type.Bay.ToString();

			Relationship rel = new Relationship();
			rel.created = startTime;
			rel.name = "test2";
			simulator.RemoveRelationship(node1, node2, deletionTime, rel);
		}

		public void SimulateAddingNewRelationship(DateTime startTime)
		{
			Node node1 = new Node();
			node1.mRID = "48f7be3a-e9ba-4adc-9aa2-58e8fe7d25ff_PB";
			node1.created = "2019-02-03T11:00:24";
			node1.type = Type.Breaker.ToString();

			Node node2 = new Node();
			node2.mRID = "042d64d4-8d58-46a9-9191-e8ecdd7711c5_PB";
			node2.created = "2019-10-28T11:00:24";
			node2.type = Type.Bay.ToString();

			Relationship rel = new Relationship();
			rel.created = startTime;
			rel.name = "test2";

			simulator.AddNewRelationship(node1, node2, rel);
		}

		public void SimulateUpdateExistingNode(string startTimeStr)
		{
			simulator.UpdateExistingNode("48f7be3a-e9ba-4adc-9aa2-58e8fe7d25ff_PB", "Breaker", startTimeStr, 1);
		}

		public void SimulateRemoveNode(string startTimeStr)
		{
			simulator.RemoveNode("042d64d4-8d58-46a9-9191-e8ecdd7711c5_PB", Type.Bay, "2019-10-28T11:00:24", startTimeStr);
		}

		public string ConvertDateTimeToString(DateTime dateTime)
		{
			return $"{dateTime.Year}-{dateTime.Month}-{dateTime.Day}T{dateTime.Hour}:{dateTime.Minute}:{dateTime.Second}";
		}
	}
}
