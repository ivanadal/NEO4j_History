using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Neo4j
{
	public class Breaker : Node
	{
	  	public string access { get; set; }
		public bool noReclosing { get; set; }
		public double interruptionTime { get; set; }
		public string aor { get; set; }
		public DateTime created { get; set; }
		public string importance { get; set; }
		public bool syncCheck { get; set; }
		public bool isolating { get; set; }
		public string extendedStatus { get; set; }
		public double peakCurrent { get; set; }
		public double failureRate { get; set; }
		public double ratedCurrent { get; set; }
	}
}
