namespace OOP_Pract03_Ex03
{
    public partial class Form1 : Form
    {
        private Context context;
        public Form1()
        {
            InitializeComponent();
            context = new Context(new AddStrategy()); // початкова стратегія — додавання
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void ExecuteStrategy()
        {
            if (int.TryParse(textBox1.Text, out int a) && int.TryParse(textBox2.Text, out int b))
            {
                int result = context.ExecuteStrategy(a, b);
                lbl_result.Text = "Результат: " + result;
            }
            else
            {
                lbl_result.Text = "Введи два числа!";
                lbl_sign.Text = "!";
            }
        }

        // Інтерфейс стратегії
        public interface IStrategy
        {
            int Execute(int a, int b);
        }

        // Стратегія: додавання
        public class AddStrategy : IStrategy
        {
            public int Execute(int a, int b) => a + b;
        }

        // Стратегія: віднімання
        public class differenceStrategy : IStrategy
        {
            public int Execute(int a, int b) => a - b;
        }

        // Контекст, який використовує стратегію
        public class Context
        {
            private IStrategy strategy;

            public Context(IStrategy strategy)
            {
                this.strategy = strategy;
            }

            public void SetStrategy(IStrategy newStrategy)
            {
                strategy = newStrategy;
            }

            public int ExecuteStrategy(int a, int b)
            {
                return strategy.Execute(a, b);
            }
        }

        private void btn_add_Click_1(object sender, EventArgs e)
        {
            lbl_sign.Text = "+";
            context.SetStrategy(new AddStrategy());
            ExecuteStrategy();
        }

        private void btn_diff_Click_1(object sender, EventArgs e)
        {
            lbl_sign.Text = "-";
            context.SetStrategy(new differenceStrategy());
            ExecuteStrategy();
        }
    }
}
