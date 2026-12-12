using Diss.Simulation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Diss.Simulation
{
    public abstract class EventCore : SimulatedCore
    {
        public class SysEvent : Event
        {
            private double step;
            private int delay;
            private Action<double>? action;
            public SysEvent(double step, int delay, Action<double>? a = null)
            {
                if (!double.IsFinite(step) || step < 0 || delay < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(step));
                }
                this.step = step;
                this.delay = delay;
                action = a;
            }

            public override void Execute()
            {

                if (Core.Slow && !Core.Stop && step > 0)
                {
                    //vybrat ako parameter
                    Time = Core.ActualSimulatedTime + step;
                    Core.AddEvent(this);
                    if (action != null)
                    {
                        action.Invoke(Core.ActualSimulatedTime);
                    }
                    Thread.Sleep(delay);
                }
            }

            public void SetValues(double step, int delay)
            {
                if (!double.IsFinite(step) || step < 0 || delay < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(step));
                }
                this.step = step;
                this.delay = delay;
            }
        }
        private PriorityQueue<Event, (double Time, long Order)> EventsCalendar = new PriorityQueue<Event, (double Time, long Order)>();
        private long eventOrder;
        private volatile bool freeze;
        public double ActualSimulatedTime { get; set; } = 0.0;
        public double MaxSimulatedTime { get; }
        public SysEvent SystemEvent { get; }
        public Event? FirstEvent { get; set; }
        public bool Freeze { get { return freeze; } set { freeze = value; } }

        public bool Slow { get; set; } = false;

        public EventCore(double maxSimulatedTime = 0.0, Action<double>? a = null, Event? firstEvent = null, int delaySlow = 0, double stepSlow = 0.0)
        {
            if (!double.IsFinite(maxSimulatedTime) || maxSimulatedTime < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxSimulatedTime));
            }
            MaxSimulatedTime = maxSimulatedTime;
            SystemEvent = new SysEvent(stepSlow, delaySlow, a);
            FirstEvent = firstEvent;
            ActualSimulatedTime = 0.0;

        }
        public void SlowIt(bool slow, EventCore core)
        {
            if (Slow == slow) return;
            Slow = slow;
            if (Slow)
            {
                SystemEvent.Time = ActualSimulatedTime;
                SystemEvent.Core = core;
                AddEvent(SystemEvent);
            }
        }
        public void AddEvent(Event? e)
        {
            if (e == null || !double.IsFinite(e.Time) || e.Time < ActualSimulatedTime)
            {
                throw new ArgumentException("ActualSimulatedTime is bigger than EventTime, or event is null.");
            }
            EventsCalendar.Enqueue(e, (e.Time, eventOrder++));
        }
        protected void ClearCalendar()
        {
            EventsCalendar.Clear();
            eventOrder = 0;
        }

        public override void Replication()
        {
            while (!Stop && ActualSimulatedTime < MaxSimulatedTime && EventsCalendar.Count > 0)
            {
                while (Freeze && !Stop)
                {
                    Thread.Sleep(20);
                }
                if (Stop) break;
                Event e = EventsCalendar.Dequeue();
                if (e.Time >= MaxSimulatedTime)
                {
                    ActualSimulatedTime = MaxSimulatedTime;
                    break;
                }
                ActualSimulatedTime = e.Time;
                e.Execute();
            }
        }
    }
}
