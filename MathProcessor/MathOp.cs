namespace FSMCalc.Processor
{
    internal struct MathOp
    {
        internal bool isReady { get; set; }

        public int Index {  get; set; }
        public int Offset { get; set; }
        public int Range { get; set; }
        public double Result { get; set; }    
    }
}