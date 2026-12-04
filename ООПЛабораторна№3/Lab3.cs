using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

/*
 * Структура програми (Лабораторна робота №3, високий рівень):
 * 1. InputHelper      — статичний утилітний клас для безпечного зчитування та валідації даних.
 * 2. CalculatorModule — модуль калькулятора (інкапсуляція, пам'ять, історія).
 * 3. ShapesModule     — модуль геометричних фігур (успадкування, поліморфізм, порівняння площ).
 * 4. EmployeesModule  — модуль працівників (абстракція, бонуси, розрахунок податків).
 * 5. DevicesModule    — модуль пристроїв (інтерфейси IPowerable, IVolumeControl).
 * 6. Program          — точка входу, головне меню та збереження стану всіх модулів протягом сесії.
 */

namespace Lab3
{
    #region Допоміжний клас для валідації введення

    // Інкапсулює логіку перевірки введення користувача, щоб програма не падала через FormatException
    public static class InputHelper
    {
        // Зчитує ціле число в заданих межах; повторює запит, доки введення не стане коректним
        public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim();

                if (int.TryParse(input, out int value) && value >= min && value <= max)
                    return value;

                Console.WriteLine($"[Помилка] Введіть ціле число в діапазоні від {min} до {max}.");
            }
        }

        // Зчитує дробове число; автоматично приймає як крапку, так і кому як роздільник
        public static double ReadDouble(string prompt, double min = double.MinValue, double max = double.MaxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim().Replace(',', '.');

                if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double value)
                    && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine("[Помилка] Введіть коректне число у допустимому діапазоні.");
            }
        }

        // Гарантує, що користувач не ввів порожній рядок або самі пробіли
        public static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                Console.WriteLine("[Помилка] Рядок не може бути порожнім.");
            }
        }

        // Пауза перед очищенням екрана, щоб користувач встиг прочитати вивід
        public static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
            Console.ReadKey(true);
        }
    }

    #endregion

    #region Модуль 1: Калькулятор (Інкапсуляція + Пам'ять + Історія)

    // Логіка обчислень відділена від інтерфейсу; стан (_result, _memory, _history) прихований від прямих змін ззовні
    public class Calculator
    {
        private double _result;
        private double _memory;
        private readonly List<string> _history = new List<string>();

        // Приватний метод: єдина точка оновлення результату та запису операції в історію
        private void SetResult(double value, string record)
        {
            _result = value;
            _history.Add(record);
        }

        // Публічні гетери для безпечного читання стану
        public double GetResult() => _result;
        public double GetMemory() => _memory;
        public IReadOnlyList<string> GetHistory() => _history.AsReadOnly(); // Повертає список тільки для читання

        public void Add(double a, double b) => SetResult(a + b, $"{a} + {b} = {a + b:F4}");
        public void Subtract(double a, double b) => SetResult(a - b, $"{a} - {b} = {a - b:F4}");
        public void Multiply(double a, double b) => SetResult(a * b, $"{a} * {b} = {a * b:F4}");

        // Повертає false при діленні на нуль, щоб UI не виводив старий результат як новий
        public bool Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("[Помилка] Ділення на нуль неможливе.");
                return false;
            }
            SetResult(a / b, $"{a} / {b} = {a / b:F4}");
            return true;
        }

        public bool Modulus(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("[Помилка] Залишок від ділення на нуль неможливий.");
                return false;
            }
            SetResult(a % b, $"{a} % {b} = {a % b:F4}");
            return true;
        }

        public void Power(double a, double b) => SetResult(Math.Pow(a, b), $"{a} ^ {b} = {Math.Pow(a, b):F4}");

        // Робота з регістром пам'яті калькулятора (MS, M+, M-, MC)
        public void MemorySave() => _memory = _result;
        public void MemoryAdd() => _memory += _result;
        public void MemorySubtract() => _memory -= _result;
        public void MemoryClear() => _memory = 0;
    }

    // Консольний інтерфейс (UI) для взаємодії з об'єктом Calculator
    public class CalculatorModule
    {
        private readonly Calculator _calculator = new Calculator();

        public Calculator GetCalculator() => _calculator;

        // Основний цикл підменю калькулятора
        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== МОДУЛЬ 1: КАЛЬКУЛЯТОР (ІНКАПСУЛЯЦІЯ) ===");
                Console.WriteLine($"Поточний результат: {_calculator.GetResult():F4} | Пам'ять (M): {_calculator.GetMemory():F4}");
                Console.WriteLine("--------------------------------------------");
                Console.WriteLine("1. Додавання (+)");
                Console.WriteLine("2. Віднімання (-)");
                Console.WriteLine("3. Множення (*)");
                Console.WriteLine("4. Ділення (/)");
                Console.WriteLine("5. Залишок від ділення (%)");
                Console.WriteLine("6. Піднесення до степеня (^)");
                Console.WriteLine("7. Пам'ять: зберегти поточний результат (MS)");
                Console.WriteLine("8. Пам'ять: додати поточний результат (M+)");
                Console.WriteLine("9. Пам'ять: відняти поточний результат (M-)");
                Console.WriteLine("10. Пам'ять: очистити (MC)");
                Console.WriteLine("11. Переглянути історію обчислень");
                Console.WriteLine("0. Повернутися до головного меню");

                int choice = InputHelper.ReadInt("\nВаш вибір (0-11): ", 0, 11);
                if (choice == 0) break;

                if (choice >= 1 && choice <= 6)
                {
                    double a = ReadOperandWithMemory("перший");
                    double b = ReadOperandWithMemory("другий");
                    bool success = true;

                    switch (choice)
                    {
                        case 1: _calculator.Add(a, b); break;
                        case 2: _calculator.Subtract(a, b); break;
                        case 3: _calculator.Multiply(a, b); break;
                        case 4: success = _calculator.Divide(a, b); break;
                        case 5: success = _calculator.Modulus(a, b); break;
                        case 6: _calculator.Power(a, b); break;
                    }

                    if (success)
                        Console.WriteLine($"Результат: {_calculator.GetResult():F4}");
                }
                else
                {
                    switch (choice)
                    {
                        case 7:
                            _calculator.MemorySave();
                            Console.WriteLine($"У пам'ять збережено: {_calculator.GetMemory():F4}");
                            break;
                        case 8:
                            _calculator.MemoryAdd();
                            Console.WriteLine($"Пам'ять оновлено (M+): {_calculator.GetMemory():F4}");
                            break;
                        case 9:
                            _calculator.MemorySubtract();
                            Console.WriteLine($"Пам'ять оновлено (M-): {_calculator.GetMemory():F4}");
                            break;
                        case 10:
                            _calculator.MemoryClear();
                            Console.WriteLine("Пам'ять очищено.");
                            break;
                        case 11:
                            ShowHistory();
                            break;
                    }
                }

                InputHelper.Pause();
            }
        }

        // Дозволяє підставити замість числа значення з пам'яті ('M') або останній результат ('R')
        private double ReadOperandWithMemory(string name)
        {
            Console.Write($"Введіть {name} операнд (або 'M' для пам'яті, 'R' для останнього результату): ");
            while (true)
            {
                string input = Console.ReadLine()?.Trim();
                if (string.Equals(input, "M", StringComparison.OrdinalIgnoreCase))
                    return _calculator.GetMemory();
                if (string.Equals(input, "R", StringComparison.OrdinalIgnoreCase))
                    return _calculator.GetResult();

                if (double.TryParse(input?.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
                    return value;

                Console.Write("[Помилка] Введіть число, 'M' або 'R': ");
            }
        }

        private void ShowHistory()
        {
            var history = _calculator.GetHistory();
            Console.WriteLine("\n--- Історія обчислень ---");
            if (history.Count == 0)
            {
                Console.WriteLine("Історія порожня.");
                return;
            }
            for (int i = 0; i < history.Count; i++)
                Console.WriteLine($"{i + 1}. {history[i]}");
        }
    }

    #endregion

    #region Модуль 2: Геометричні фігури (Успадкування + Поліморфізм)

    // Базовий клас для всіх фігур; реалізує IComparable<Shape> для порівняння та сортування за площею
    public class Shape : IComparable<Shape>
    {
        protected string color; // Доступне в похідних класах, але приховане ззовні
        public string Color => color;

        public Shape(string color)
        {
            this.color = color;
        }

        // Віртуальні методи, які перевизначаються (override) у кожній конкретній фігурі
        public virtual void Draw()
        {
            Console.WriteLine($"Малюємо фігуру кольору {color}");
        }

        public virtual double CalculateArea() => 0;

        public virtual string GetShortName() => $"Фігура ({color})";

        // Порівнює поточну фігуру з іншою за площею (використовується у CompareShapes та List.Sort)
        public int CompareTo(Shape other)
        {
            if (other == null) return 1;
            return CalculateArea().CompareTo(other.CalculateArea());
        }
    }

    // Похідний клас: Коло (S = pi * r^2)
    public class Circle : Shape
    {
        private readonly double _radius;

        public Circle(string color, double radius) : base(color)
        {
            _radius = radius;
        }

        public override void Draw() =>
            Console.WriteLine($"Коло | Колір: {color}, радіус: {_radius}, площа: {CalculateArea():F2}");

        public override double CalculateArea() => Math.PI * _radius * _radius;

        public override string GetShortName() => $"Коло ({color}, r={_radius})";
    }

    // Похідний клас: Прямокутник (S = width * height)
    public class Rectangle : Shape
    {
        private readonly double _width;
        private readonly double _height;

        public Rectangle(string color, double width, double height) : base(color)
        {
            _width = width;
            _height = height;
        }

        public override void Draw() =>
            Console.WriteLine($"Прямокутник | Колір: {color}, розміри: {_width}x{_height}, площа: {CalculateArea():F2}");

        public override double CalculateArea() => _width * _height;

        public override string GetShortName() => $"Прямокутник ({color}, {_width}x{_height})";
    }

    // Похідний клас: Трикутник (площа за формулою Герона)
    public class Triangle : Shape
    {
        private readonly double _a, _b, _c;

        public Triangle(string color, double a, double b, double c) : base(color)
        {
            _a = a;
            _b = b;
            _c = c;
        }

        // Перевірка нерівності трикутника перед створенням об'єкта
        public static bool IsValid(double a, double b, double c) =>
            a > 0 && b > 0 && c > 0 && (a + b > c) && (a + c > b) && (b + c > a);

        public override void Draw() =>
            Console.WriteLine($"Трикутник | Колір: {color}, сторони: {_a}, {_b}, {_c}, площа: {CalculateArea():F2}");

        public override double CalculateArea()
        {
            double s = (_a + _b + _c) / 2;
            return Math.Sqrt(s * (s - _a) * (s - _b) * (s - _c));
        }

        public override string GetShortName() => $"Трикутник ({color}, {_a}/{_b}/{_c})";
    }

    // Додатковий похідний клас: Трапеція (S = (a + b) / 2 * h)
    public class Trapezoid : Shape
    {
        private readonly double _baseA, _baseB, _height;

        public Trapezoid(string color, double baseA, double baseB, double height) : base(color)
        {
            _baseA = baseA;
            _baseB = baseB;
            _height = height;
        }

        public override void Draw() =>
            Console.WriteLine($"Трапеція | Колір: {color}, основи: {_baseA}, {_baseB}, висота: {_height}, площа: {CalculateArea():F2}");

        public override double CalculateArea() => ((_baseA + _baseB) / 2.0) * _height;

        public override string GetShortName() => $"Трапеція ({color}, a={_baseA}, b={_baseB}, h={_height})";
    }

    // Модуль управління колекцією фігур (зберігає різні типи в одному List<Shape>)
    public class ShapesModule
    {
        private readonly List<Shape> _shapes = new List<Shape>
        {
            new Circle("Червоний", 5),
            new Rectangle("Синій", 4, 6),
            new Triangle("Зелений", 3, 4, 5)
        };

        public int ShapesCount => _shapes.Count;
        public double TotalArea => _shapes.Sum(s => s.CalculateArea()); // Поліморфний підрахунок сумарної площі

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== МОДУЛЬ 2: ГЕОМЕТРИЧНІ ФІГУРИ (УСПАДКУВАННЯ ТА ПОЛІМОРФІЗМ) ===");
                Console.WriteLine($"Збережено фігур: {_shapes.Count} | Сумарна площа: {TotalArea:F2}");
                Console.WriteLine("------------------------------------------------------------------");
                Console.WriteLine("1. Показати всі фігури (поліморфізм)");
                Console.WriteLine("2. Додати нову фігуру");
                Console.WriteLine("3. Порівняти площі двох фігур");
                Console.WriteLine("4. Відсортувати фігури за зростанням площі");
                Console.WriteLine("0. Повернутися до головного меню");

                int choice = InputHelper.ReadInt("\nВаш вибір (0-4): ", 0, 4);
                if (choice == 0) break;

                switch (choice)
                {
                    case 1:
                        ShowShapes();
                        break;
                    case 2:
                        AddShape();
                        break;
                    case 3:
                        CompareShapes();
                        break;
                    case 4:
                        _shapes.Sort(); // Використовує Shape.CompareTo
                        Console.WriteLine("Список фігур відсортовано за площею:");
                        ShowShapes();
                        break;
                }

                InputHelper.Pause();
            }
        }

        // Викликає Draw() через базовий тип Shape — фактично виконується реалізація кожного підкласу
        private void ShowShapes()
        {
            Console.WriteLine("\n--- Колекція фігур ---");
            for (int i = 0; i < _shapes.Count; i++)
            {
                Console.Write($"{i + 1}. ");
                _shapes[i].Draw();
            }
        }

        private void AddShape()
        {
            Console.WriteLine("\nОберіть тип фігури: 1 - Коло, 2 - Прямокутник, 3 - Трикутник, 4 - Трапеція");
            int type = InputHelper.ReadInt("Тип (1-4): ", 1, 4);
            string color = InputHelper.ReadNonEmptyString("Введіть колір фігури: ");

            switch (type)
            {
                case 1:
                    double r = InputHelper.ReadDouble("Радіус (> 0): ", 0.0001);
                    _shapes.Add(new Circle(color, r));
                    break;
                case 2:
                    double w = InputHelper.ReadDouble("Ширина (> 0): ", 0.0001);
                    double h = InputHelper.ReadDouble("Висота (> 0): ", 0.0001);
                    _shapes.Add(new Rectangle(color, w, h));
                    break;
                case 3:
                    while (true)
                    {
                        double a = InputHelper.ReadDouble("Сторона A (> 0): ", 0.0001);
                        double b = InputHelper.ReadDouble("Сторона B (> 0): ", 0.0001);
                        double c = InputHelper.ReadDouble("Сторона C (> 0): ", 0.0001);
                        if (Triangle.IsValid(a, b, c))
                        {
                            _shapes.Add(new Triangle(color, a, b, c));
                            break;
                        }
                        Console.WriteLine("[Помилка] Трикутник із такими сторонами не існує (сума двох сторін має бути більшою за третю).");
                    }
                    break;
                case 4:
                    double baseA = InputHelper.ReadDouble("Нижня основа (> 0): ", 0.0001);
                    double baseB = InputHelper.ReadDouble("Верхня основа (> 0): ", 0.0001);
                    double trapH = InputHelper.ReadDouble("Висота (> 0): ", 0.0001);
                    _shapes.Add(new Trapezoid(color, baseA, baseB, trapH));
                    break;
            }

            Console.WriteLine("Фігуру успішно додано.");
        }

        // Порівнює дві вибрані фігури за площею та виводить різницю
        private void CompareShapes()
        {
            if (_shapes.Count < 2)
            {
                Console.WriteLine("Для порівняння потрібно щонайменше 2 фігури.");
                return;
            }

            ShowShapes();
            int idx1 = InputHelper.ReadInt("\nНомер першої фігури: ", 1, _shapes.Count) - 1;
            int idx2 = InputHelper.ReadInt("Номер другої фігури: ", 1, _shapes.Count) - 1;

            Shape s1 = _shapes[idx1];
            Shape s2 = _shapes[idx2];
            double diff = Math.Abs(s1.CalculateArea() - s2.CalculateArea());

            Console.WriteLine($"\n{s1.GetShortName()} -> Площа: {s1.CalculateArea():F2}");
            Console.WriteLine($"{s2.GetShortName()} -> Площа: {s2.CalculateArea():F2}");

            int cmp = s1.CompareTo(s2);
            if (cmp > 0)
                Console.WriteLine($"Перша фігура більша на {diff:F2}.");
            else if (cmp < 0)
                Console.WriteLine($"Друга фігура більша на {diff:F2}.");
            else
                Console.WriteLine("Площі фігур рівні.");
        }
    }

    #endregion

    #region Модуль 3: Працівники (Абстракція + Бонуси та Податки)

    // Абстрактний базовий клас: задає спільний шаблон і податкові правила, але не дозволяє створювати екземпляр напряму
    public abstract class Employee
    {
        private const double IncomeTaxRate = 0.18;  // ПДФО 18%
        private const double MilitaryTaxRate = 0.05; // Військовий збір 5%

        public string Name { get; set; }
        public int ID { get; set; }
        public double Bonus { get; private set; } // Змінюється тільки через метод AddBonus

        protected Employee(string name, int id)
        {
            Name = name;
            ID = id;
        }

        public void AddBonus(double amount)
        {
            if (amount > 0) Bonus += amount;
        }

        public void DisplayBasicInfo()
        {
            Console.WriteLine($"ID: {ID} | Ім'я: {Name}");
        }

        // Абстрактні методи — обов'язкові для реалізації в усіх похідних класах
        public abstract double CalculateSalary();
        public abstract string GetJobDescription();

        // Спільна бізнес-логіка розрахунку податків і чистої виплати для всіх типів працівників
        public double CalculateGrossTotal() => CalculateSalary() + Bonus;
        public double CalculateTaxes() => CalculateGrossTotal() * (IncomeTaxRate + MilitaryTaxRate);
        public double CalculateNetSalary() => CalculateGrossTotal() - CalculateTaxes();
    }

    // Похідний клас для погодинної оплати (ставка * години)
    public class HourlyEmployee : Employee
    {
        public double HourlyRate { get; set; }
        public int HoursWorked { get; set; }

        public HourlyEmployee(string name, int id, double hourlyRate, int hoursWorked) : base(name, id)
        {
            HourlyRate = hourlyRate;
            HoursWorked = hoursWorked;
        }

        public override double CalculateSalary() => HourlyRate * HoursWorked;

        public override string GetJobDescription() =>
            $"Погодинний працівник ({HourlyRate} грн/год, {HoursWorked} год).";
    }

    // Похідний клас для фіксованої місячної зарплати
    public class SalariedEmployee : Employee
    {
        public double MonthlySalary { get; set; }

        public SalariedEmployee(string name, int id, double monthlySalary) : base(name, id)
        {
            MonthlySalary = monthlySalary;
        }

        public override double CalculateSalary() => MonthlySalary;

        public override string GetJobDescription() =>
            "Штатний працівник із фіксованою місячною ставкою.";
    }

    // Модуль управління базою працівників та зарплатною відомістю
    public class EmployeesModule
    {
        private readonly List<Employee> _employees = new List<Employee>
        {
            new HourlyEmployee("Петро", 1001, 150, 160),
            new SalariedEmployee("Марія", 1002, 25000)
        };

        private int _nextId = 1003; // Автоінкремент для нових працівників

        public int EmployeesCount => _employees.Count;
        public double TotalNetPayroll => _employees.Sum(e => e.CalculateNetSalary());

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== МОДУЛЬ 3: ПРАЦІВНИКИ (АБСТРАКЦІЯ, БОНУСИ, ПОДАТКИ) ===");
                Console.WriteLine($"Працівників у базі: {_employees.Count} | Загалом до виплати: {TotalNetPayroll:F2} грн");
                Console.WriteLine("----------------------------------------------------------");
                Console.WriteLine("1. Показати відомість по всіх працівниках");
                Console.WriteLine("2. Додати працівника");
                Console.WriteLine("3. Нарахувати бонус працівнику");
                Console.WriteLine("0. Повернутися до головного меню");

                int choice = InputHelper.ReadInt("\nВаш вибір (0-3): ", 0, 3);
                if (choice == 0) break;

                switch (choice)
                {
                    case 1:
                        ShowEmployees();
                        break;
                    case 2:
                        AddEmployee();
                        break;
                    case 3:
                        GrantBonus();
                        break;
                }

                InputHelper.Pause();
            }
        }

        private void ShowEmployees()
        {
            Console.WriteLine("\n--- Зарплатна відомість ---");
            foreach (Employee emp in _employees)
            {
                emp.DisplayBasicInfo();
                Console.WriteLine($"   Посада: {emp.GetJobDescription()}");
                Console.WriteLine($"   Базова: {emp.CalculateSalary():F2} грн | Бонус: {emp.Bonus:F2} грн");
                Console.WriteLine($"   Податки (23%): -{emp.CalculateTaxes():F2} грн | До виплати: {emp.CalculateNetSalary():F2} грн\n");
            }
        }

        private void AddEmployee()
        {
            Console.WriteLine("\nТип працівника: 1 - Погодинний, 2 - Штатний");
            int type = InputHelper.ReadInt("Тип (1-2): ", 1, 2);
            string name = InputHelper.ReadNonEmptyString("Ім'я працівника: ");

            if (type == 1)
            {
                double rate = InputHelper.ReadDouble("Ставка за годину (грн): ", 1);
                int hours = InputHelper.ReadInt("Відпрацьовані години: ", 1, 744);
                _employees.Add(new HourlyEmployee(name, _nextId++, rate, hours));
            }
            else
            {
                double salary = InputHelper.ReadDouble("Місячний оклад (грн): ", 1);
                _employees.Add(new SalariedEmployee(name, _nextId++, salary));
            }

            Console.WriteLine("Працівника успішно додано.");
        }

        // Пошук працівника за ID через LINQ (FirstOrDefault) і додавання премії
        private void GrantBonus()
        {
            ShowEmployees();
            int id = InputHelper.ReadInt("Введіть ID працівника для нарахування бонусу: ");
            Employee emp = _employees.FirstOrDefault(e => e.ID == id);

            if (emp == null)
            {
                Console.WriteLine("[Помилка] Працівника з таким ID не знайдено.");
                return;
            }

            double bonus = InputHelper.ReadDouble("Розмір бонусу (грн): ", 1);
            emp.AddBonus(bonus);
            Console.WriteLine($"Працівнику {emp.Name} нараховано бонус {bonus:F2} грн.");
        }
    }

    #endregion

    #region Модуль 4: Пристрої (Інтерфейси + Додатковий інтерфейс)

    // Контракт живлення: будь-який пристрій із цим інтерфейсом можна вмикати та вимикати
    public interface IPowerable
    {
        string DeviceName { get; }
        bool IsPoweredOn { get; }
        void TurnOn();
        void TurnOff();
    }

    // Додатковий контракт для пристроїв, які підтримують регулювання гучності
    public interface IVolumeControl
    {
        int Volume { get; }
        void SetVolume(int level);
    }

    // Реалізує обидва інтерфейси (живлення + гучність) та має власний метод ChangeChannel
    public class TV : IPowerable, IVolumeControl
    {
        private bool _isPowered;
        private int _volume = 25;
        private int _currentChannel = 1;

        public string DeviceName => "Телевізор";
        public bool IsPoweredOn => _isPowered;
        public int Volume => _volume;

        public void TurnOn()
        {
            _isPowered = true;
            Console.WriteLine($"Телевізор увімкнено. Активний канал: {_currentChannel}, гучність: {_volume}%.");
        }

        public void TurnOff()
        {
            _isPowered = false;
            Console.WriteLine("Телевізор вимкнено.");
        }

        public void ChangeChannel(int channel)
        {
            if (!_isPowered)
            {
                Console.WriteLine("[Помилка] Неможливо перемкнути канал — телевізор вимкнено.");
                return;
            }
            _currentChannel = channel;
            Console.WriteLine($"Телевізор перемкнено на канал {_currentChannel}.");
        }

        public void SetVolume(int level)
        {
            if (!_isPowered)
            {
                Console.WriteLine("[Помилка] Увімкніть телевізор, щоб змінити гучність.");
                return;
            }
            _volume = Math.Clamp(level, 0, 100); // Обмежує значення в межах [0; 100]
            Console.WriteLine($"Гучність телевізора встановлено на {_volume}%.");
        }
    }

    // Реалізує лише IPowerable (не має IVolumeControl)
    public class Computer : IPowerable
    {
        private bool _isPowered;

        public string DeviceName => "Комп'ютер";
        public bool IsPoweredOn => _isPowered;

        public void TurnOn()
        {
            _isPowered = true;
            Console.WriteLine("Комп'ютер запускається. Завантаження ОС...");
        }

        public void TurnOff()
        {
            _isPowered = false;
            Console.WriteLine("Комп'ютер вимикається. Збереження даних...");
        }

        public void RunProgram(string programName)
        {
            if (!_isPowered)
            {
                Console.WriteLine("[Помилка] Неможливо запустити програму — комп'ютер вимкнено.");
                return;
            }
            Console.WriteLine($"На комп'ютері запущено програму: «{programName}».");
        }
    }

    // Додатковий пристрій: реалізує IPowerable та IVolumeControl
    public class SmartSpeaker : IPowerable, IVolumeControl
    {
        private bool _isPowered;
        private int _volume = 40;

        public string DeviceName => "Розумна колонка";
        public bool IsPoweredOn => _isPowered;
        public int Volume => _volume;

        public void TurnOn()
        {
            _isPowered = true;
            Console.WriteLine($"Розумна колонка готова до роботи (гучність: {_volume}%).");
        }

        public void TurnOff()
        {
            _isPowered = false;
            Console.WriteLine("Розумна колонка перейшла у режим вимкнення.");
        }

        public void PlayTrack(string track)
        {
            if (!_isPowered)
            {
                Console.WriteLine("[Помилка] Колонка вимкнена.");
                return;
            }
            Console.WriteLine($"Відтворення треку: «{track}» на гучності {_volume}%.");
        }

        public void SetVolume(int level)
        {
            if (!_isPowered)
            {
                Console.WriteLine("[Помилка] Увімкніть колонку, щоб змінити гучність.");
                return;
            }
            _volume = Math.Clamp(level, 0, 100);
            Console.WriteLine($"Гучність колонки встановлено на {_volume}%.");
        }
    }

    // Демонструє слабке зв'язування: керує будь-яким пристроєм через інтерфейс IPowerable
    public class PowerController
    {
        public void TogglePower(IPowerable device)
        {
            if (device.IsPoweredOn)
                device.TurnOff();
            else
                device.TurnOn();
        }
    }

    // Модуль взаємодії з пристроями через спільну колекцію інтерфейсу IPowerable
    public class DevicesModule
    {
        private readonly TV _tv = new TV();
        private readonly Computer _computer = new Computer();
        private readonly SmartSpeaker _speaker = new SmartSpeaker();
        private readonly PowerController _controller = new PowerController();
        private readonly List<IPowerable> _devices;

        public DevicesModule()
        {
            _devices = new List<IPowerable> { _tv, _computer, _speaker };
        }

        public int PoweredOnCount => _devices.Count(d => d.IsPoweredOn);
        public int TotalDevices => _devices.Count;

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== МОДУЛЬ 4: КЕРУВАННЯ ПРИСТРОЯМИ (ІНТЕРФЕЙСИ) ===");
                for (int i = 0; i < _devices.Count; i++)
                {
                    string status = _devices[i].IsPoweredOn ? "УВІМКНЕНО" : "ВИМКНЕНО";
                    // Перевіряємо через pattern matching, чи підтримує пристрій IVolumeControl
                    string volInfo = _devices[i] is IVolumeControl vc ? $" | Гучність: {vc.Volume}%" : "";
                    Console.WriteLine($"{i + 1}. {_devices[i].DeviceName} [{status}{volInfo}]");
                }

                Console.WriteLine("---------------------------------------------------");
                Console.WriteLine("1. Увімкнути / вимкнути пристрій (PowerController)");
                Console.WriteLine("2. Перемкнути канал на телевізорі");
                Console.WriteLine("3. Запустити програму на комп'ютері");
                Console.WriteLine("4. Увімкнути трек на розумній колонці");
                Console.WriteLine("5. Змінити гучність (для пристроїв з IVolumeControl)");
                Console.WriteLine("0. Повернутися до головного меню");

                int choice = InputHelper.ReadInt("\nВаш вибір (0-5): ", 0, 5);
                if (choice == 0) break;

                switch (choice)
                {
                    case 1:
                        int idx = InputHelper.ReadInt($"Оберіть номер пристрою (1-{_devices.Count}): ", 1, _devices.Count) - 1;
                        _controller.TogglePower(_devices[idx]);
                        break;
                    case 2:
                        int ch = InputHelper.ReadInt("Номер каналу (1-999): ", 1, 999);
                        _tv.ChangeChannel(ch);
                        break;
                    case 3:
                        string app = InputHelper.ReadNonEmptyString("Назва програми: ");
                        _computer.RunProgram(app);
                        break;
                    case 4:
                        string track = InputHelper.ReadNonEmptyString("Назва треку: ");
                        _speaker.PlayTrack(track);
                        break;
                    case 5:
                        int vIdx = InputHelper.ReadInt($"Оберіть пристрій (1-{_devices.Count}): ", 1, _devices.Count) - 1;
                        // Безпечне приведення до інтерфейсу IVolumeControl
                        if (_devices[vIdx] is IVolumeControl audioDevice)
                        {
                            int vol = InputHelper.ReadInt("Нова гучність (0-100): ", 0, 100);
                            audioDevice.SetVolume(vol);
                        }
                        else
                        {
                            Console.WriteLine("Цей пристрій не підтримує інтерфейс IVolumeControl.");
                        }
                        break;
                }

                InputHelper.Pause();
            }
        }
    }

    #endregion

    #region Головна програма (Єдина система з меню)

    class Program
    {
        static void Main(string[] args)
        {
            // Налаштування UTF-8 для коректного відображення кирилиці в консолі
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // Модулі створюються один раз до циклу меню, тому їхні дані зберігаються між перемиканнями
            var calcModule = new CalculatorModule();
            var shapesModule = new ShapesModule();
            var employeesModule = new EmployeesModule();
            var devicesModule = new DevicesModule();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("====================================================");
                Console.WriteLine("   ЛАБОРАТОРНА РОБОТА №3: ПРИНЦИПИ ООП ТА ІНТЕРФЕЙСИ");
                Console.WriteLine("====================================================");
                Console.WriteLine("1. Модуль «Калькулятор» (інкапсуляція, пам'ять)");
                Console.WriteLine("2. Модуль «Геометричні фігури» (успадкування, поліморфізм)");
                Console.WriteLine("3. Модуль «Працівники» (абстракція, бонуси, податки)");
                Console.WriteLine("4. Модуль «Пристрої» (інтерфейси IPowerable, IVolumeControl)");
                Console.WriteLine("5. Загальне зведення по поточній сесії");
                Console.WriteLine("0. Вихід");
                Console.WriteLine("====================================================");

                int choice = InputHelper.ReadInt("Оберіть модуль (0-5): ", 0, 5);
                if (choice == 0) break;

                switch (choice)
                {
                    case 1: calcModule.Run(); break;
                    case 2: shapesModule.Run(); break;
                    case 3: employeesModule.Run(); break;
                    case 4: devicesModule.Run(); break;
                    case 5:
                        // Збір актуального стану з усіх модулів для демонстрації збереження результатів
                        Console.Clear();
                        Console.WriteLine("=== ЗАГАЛЬНЕ ЗВЕДЕННЯ ПО СЕСІЇ ===");
                        Console.WriteLine($"[Калькулятор] Останній результат: {calcModule.GetCalculator().GetResult():F4}, пам'ять: {calcModule.GetCalculator().GetMemory():F4}, операцій: {calcModule.GetCalculator().GetHistory().Count}");
                        Console.WriteLine($"[Фігури]      Кількість: {shapesModule.ShapesCount}, сумарна площа: {shapesModule.TotalArea:F2}");
                        Console.WriteLine($"[Працівники]  Кількість: {employeesModule.EmployeesCount}, фонд виплат (чистими): {employeesModule.TotalNetPayroll:F2} грн");
                        Console.WriteLine($"[Пристрої]    Увімкнено: {devicesModule.PoweredOnCount} із {devicesModule.TotalDevices}");
                        InputHelper.Pause();
                        break;
                }
            }
        }
    }

    #endregion
}