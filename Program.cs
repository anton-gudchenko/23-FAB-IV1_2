namespace _23_FAB_IV1_2
{
    enum Input
    {
        Point1Success,
        Point1Fail,
        Point2Success,
        Point2Fail,
        Point3Success,
        Point3Fail,
        Point4Success,
        Point4Fail,
        Point5Success,
        Point5Fail,
        Point6Success,
        Point6Fail,
        Point7Success,
        Point7Fail
    }

    enum Output
    {
        Success,
        Fail
    }

    enum State
    {
        Start,
        Point1,
        Point2,
        Point3,
        Point4,
        Point5,
        Point6,
        Finish,
        Failed
    }

    class SkiStateMachine
    {
        public State State { get; private set; } = State.Start;

        public Output Handle(Input input)
        {
            switch (State)
            {
                case State.Start:
                    if (input == Input.Point1Success)
                    {
                        State = State.Point1;
                        return Output.Success;
                    }
                    else
                    {
                        State = State.Failed;
                        return Output.Fail;
                    }
                case State.Point1:
                    if (input == Input.Point2Success)
                    {
                        State = State.Point2;
                        return Output.Success;
                    }
                    else
                    {
                        State = State.Failed;
                        return Output.Fail;
                    }
                case State.Point2:
                    if (input == Input.Point3Success)
                    {
                        State = State.Point3;
                        return Output.Success;
                    }
                    else
                    {
                        State = State.Failed;
                        return Output.Fail;
                    }
                case State.Point3:
                    if (input == Input.Point4Success)
                    {
                        State = State.Point4;
                        return Output.Success;
                    }
                    else
                    {
                        State = State.Failed;
                        return Output.Fail;
                    }
                case State.Point4:
                    if (input == Input.Point5Success)
                    {
                        State = State.Point5;
                        return Output.Success;
                    }
                    else
                    {
                        State = State.Failed;
                        return Output.Fail;
                    }
                case State.Point5:
                    if (input == Input.Point6Success)
                    {
                        State = State.Point6;
                        return Output.Success;
                    }
                    else
                    {
                        State = State.Failed;
                        return Output.Fail;
                    }
                case State.Point6:
                    if (input == Input.Point7Success)
                    {
                        State = State.Finish;
                        return Output.Success;
                    }
                    else
                    {
                        State = State.Failed;
                        return Output.Fail;
                    }
                case State.Finish:
                    State = State.Start;
                    return Output.Success;
                default:
                    return Output.Fail;
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            SkiStateMachine sst = new();
            for (int i = 1; i <= 7; i++)
            {
                Console.WriteLine($"Введите результат прохождения контрольной точки {i} (у или п): ");
                string input = Console.ReadLine()?.Trim().ToLower() ?? "";
                Input skiInput;
                if (input == "у")
                    skiInput = Enum.Parse<Input>($"Point{i}Success");
                else if (input == "п")
                    skiInput = Enum.Parse<Input>($"Point{i}Fail");
                else
                {
                    Console.WriteLine("Недопустимый ввод. Ожидается 'у' или 'п'.");
                    return;
                }
                sst.Handle(skiInput);
            }
            if (sst.State == State.Finish)
                Console.WriteLine("Вы успешно сдали нормативы.");
            else
                Console.WriteLine("Вы не сдали нормативы.");
        }
    }
}
