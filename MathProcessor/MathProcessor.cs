using FSMCalc.Processor.States;
using FSMCalc.Parser;
using FSMCalc.Parser.Tokens;
using System;
using System.Collections.Generic;
using System.Text;
using FSMCalc.Enums;

namespace FSMCalc.Processor
{
    internal class MathProcessor
    {
        public static readonly IMathState Scanning = new ScanningState();
        public static readonly IMathState Computing = new ComputingState();
        public static readonly IMathState Simplyfying = new SimplifyingState();
        private IMathState _currentState;
        public string RawExpression { get; internal set; }
        public string CurrentExpression { get; internal set; }
        public List<IToken> Tokens { get; internal set; }

        public Precedence CurrentPriority {  get; internal set; }
        //public List<int> SentenceBuffer { get; internal set; }


        public MathOp CurrentOperation;
        //public Dictionary<int, (double, int, int)> ComputedSentenceBuffer { get; internal set; }

        public bool IsRunning = false;
        public MathProcessor(string expression)
        {
            CurrentOperation = new MathOp();
            //SentenceBuffer = new List<int>();
            //ComputedSentenceBuffer = new Dictionary<int, (double, int, int)>();
            CurrentPriority = Precedence.Prefix;
            RawExpression = expression;
            CurrentExpression = RawExpression;
            Tokens = ExpressionParser.Parse(RawExpression);
            _currentState = Scanning;
        }

        public void Start()
        {
            IsRunning = true;
            _currentState.Execute(this);
        }

        public void Update()
        {
            if (Tokens.Count == 1) IsRunning = false;
            _currentState?.Execute(this);
        }

        public double GetResult()
        {
            if (!IsRunning && Tokens[0] is NumberToken t)
                //return double.Parse((Tokens[0] as NumberToken).val);

                return t.val;
            return -1;
        }
        public void TransitionTo(IMathState state)
        {
            _currentState = state;
        }

        internal void ChangePriority()
        {

            CurrentPriority = CurrentPriority switch
            {
                Precedence.Prefix => Precedence.Call,
                Precedence.Call => Precedence.Product,
                Precedence.Product => Precedence.Sum,
                _ => CurrentPriority,
            };
        }

        internal void ChangePriority(Precedence precedence)
        {
            CurrentPriority = precedence;
        }
    }

}
