using LabsUtil;

namespace Lab10
{
    public class InitClass : IInit
    {
        public string Caption { get; private set; }
        public int Value { get; private set; }

        public InitClass()
        {
            Caption = "";
            Value = 0;
        }

        public void Init()
        {
            Caption = PstuUtil.TryReadT<string>("Caption: ");
            Value = PstuUtil.TryReadT<int>("Value: ");
        }

        public void RandomInit()
        {
            Caption = System.Guid.NewGuid().ToString();
            Value = new Random().Next(0, 1000);
        }

        public void Show()
        {
            System.Console.WriteLine($"INIT CLASS: {Caption}, value: {Value}");
        }
    }
}
