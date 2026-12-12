namespace Diss.Simulation
{
    public abstract class SimulatedCore
    {
        private volatile bool stop;
        public bool Stop { get { return stop; } set { stop = value; } }
        public int CompletedReplications { get; private set; }
        public abstract void Replication();
        public abstract void BeforeSimulation();
        public abstract void AfterSimulation();
        public abstract void BeforeReplication();
        public abstract void AfterReplication();

        public void Simulate(int countOfReplications)
        {
            if (countOfReplications <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(countOfReplications));
            }
            Stop = false;
            CompletedReplications = 0;
            BeforeSimulation();
            for (int i = 1; i <= countOfReplications && !Stop; i++)
            {
                BeforeReplication();
                Replication();
                if (!Stop)
                {
                    CompletedReplications++;
                    AfterReplication();
                }
            }
            AfterSimulation();
        }
    }
}
