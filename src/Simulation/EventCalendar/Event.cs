using Diss.Simulation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diss.Simulation
{
    public abstract class Event
    {
        public double Time { get; set; }
        public EventCore Core { get; set; }
        public abstract void Execute();
    }
}
