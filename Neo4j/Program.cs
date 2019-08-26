using System;
using Neo4jClient;

namespace Neo4j
{
	class Program
	{
		static void Main(string[] args)
		{
            GraphClient graphClient = new GraphClient(new Uri("http://localhost:7474/db/data"), "neo4j", "cistGraph");
            graphClient.Connect();
            //ImporterWithoutProxy importer = new ImporterWithoutProxy(graphClient);
            //importer.Import();
            ImportFromSQLDBScenario2 importSQL = new ImportFromSQLDBScenario2(graphClient);
            importSQL.ImportFromSQL();

            //GidsPreparation gidsPrep = new GidsPreparation();
            //gidsPrep.Prepare();

        }
    }
}

