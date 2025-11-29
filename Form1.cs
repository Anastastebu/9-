using System; 
using System.Windows.Forms; 

namespace My_Indexer_Project
{
    
    public partial class Form1 : Form
    {
        // Конструктор форми: цей метод запускається найпершим при старті програми
        public Form1()
        {
            InitializeComponent(); 

           
        }

        // --- 1. СТРУКТУРА BOOK (КНИГА) ---
        // Використовуємо struct, бо це легкий тип даних для збереження інформації про один об'єкт.
        public struct Book
        {
            public string Title;  // Поле для назви книги
            public string Author; // Поле для автора
            public int Year;      // Поле для року видання

            // Перевизначаємо метод ToString().
            // Це потрібно для правого вікна: коли ми скажемо "виведи книгу", 
            // програма використає саме цей шаблон тексту.
            public override string ToString()
            {
                return "Книга " + Title + " Автор " + Author + " Рік " + Year;
            }
        }

        // --- 2. КЛАС LibraryShelf (КНИЖКОВА ПОЛИЦЯ) ---
        // Це основний клас, який містить ІНДЕКСАТОР. Він працює як "розумний масив".
        public class LibraryShelf
        {
            // Внутрішній масив, де фізично зберігаються книги. Він private, тому ззовні до нього не доступитися.
            private Book[] books;

            // Властивість, що зберігає розмір полиці (місткість).
            public int Capacity;

            // Код помилки: зберігає статус останньої операції.
            // 0 - Все добре (OK)
            // 1 - Помилка індексу (такої полиці не існує)
            // 2 - Помилка даних (логічна помилка, наприклад, неправильний рік)
            public int ErrorCode;

            // Конструктор класу: створює полицю на вказану кількість місць (size)
            public LibraryShelf(int size)
            {
                books = new Book[size]; // Виділяємо пам'ять
                Capacity = size;        // Запам'ятовуємо розмір
                ErrorCode = 0;          // Скидаємо лічильник помилок
            }

            // --- ГОЛОВНИЙ ЕЛЕМЕНТ: ІНДЕКСАТОР ---
            // Дозволяє звертатися до об'єкта як shelf[0], shelf[1] тощо.
            public Book this[int index]
            {
                // Блок GET: спрацьовує, коли ми ЧИТАЄМО дані (var b = shelf[0])
                get
                {
                    // Перевіряємо, чи індекс знаходиться в межах масиву
                    if (IsIndexValid(index))
                    {
                        ErrorCode = 0;        // Помилок немає
                        return books[index];  // Повертаємо книгу з масиву
                    }
                    else
                    {
                        ErrorCode = 1;        // Ставимо помилку "Невірний індекс"
                        return new Book();    // Повертаємо пусту книгу, щоб програма не "впала"
                    }
                }

                // Блок SET: спрацьовує, коли ми ЗАПИСУЄМО дані (shelf[0] = book)
                set
                {
                    // 1. Перевірка технічна: Чи не виходимо ми за межі масиву?
                    if (!IsIndexValid(index))
                    {
                        ErrorCode = 1; // Код помилки 1 (Індекс)
                        return;        // Перериваємо виконання, нічого не записуємо
                    }

                    // 2. Перевірка логічна (Валідація): Чи коректний рік видання?
                    // Книга не може бути старшою за 1450 рік (винахід друкарства) або з майбутнього.
                    // 'value' — це ключове слово, яке містить книгу, що ми намагаємося записати.
                    if (value.Year < 1450 || value.Year > DateTime.Now.Year + 1)
                    {
                        ErrorCode = 2; // Код помилки 2 (Неправильні дані)
                        return;        // Перериваємо виконання
                    }

                    // 3. Якщо всі перевірки пройшли успішно:
                    books[index] = value; // Записуємо книгу в масив
                    ErrorCode = 0;        // Ставимо статус "ОК"
                }
            }

            // Допоміжний метод (private), щоб не писати одну й ту ж умову двічі.
            // Повертає true, якщо індекс >= 0 і менший за розмір полиці.
            private bool IsIndexValid(int index)
            {
                return index >= 0 && index < Capacity;
            }
        }

        // --- 3. ОБРОБКА НАТИСКАННЯ КНОПКИ ---
        private void button1_Click(object sender, EventArgs e)
        {
            // Створюємо полицю рівно на 5 місць (індекси 0, 1, 2, 3, 4)
            LibraryShelf myShelf = new LibraryShelf(5);

            // Змінна sMessage буде накопичувати текст звіту для лівого вікна
            string sMessage = "";

            // --- Створення тестових даних (Книг) ---
            Book b1 = new Book { Title = "Двір шипів і троянд", Author = "Сара Дж. Масс", Year = 2022 };
            Book b2 = new Book { Title = "Гаррі Поттер", Author = "Дж. Роулінг", Year = 1997 };
            Book b3 = new Book { Title = "Кобзар", Author = "Т. Шевченко", Year = 1840 };

            // Спеціально створюємо книгу з ПОМИЛКОЮ року (500 < 1450), щоб перевірити ErrorCode 2
            Book b4_Error = new Book { Title = "Давній рукопис", Author = "Невідомий", Year = 500 };

            Book b5 = new Book { Title = "Веріті", Author = "Колін Гувер", Year = 2022 };

            // Ця книга буде використовуватися для перевірки виходу за межі масиву (ErrorCode 1)
            Book b6_Overflow = new Book { Title = "Зайва книга", Author = "Хтось", Year = 2023 };


            // --- Додавання книг на полицю через ІНДЕКСАТОР ---

            // КРОК 1: Додаємо b1 на місце [0]. Все має бути ОК.
            myShelf[0] = b1; // Викликається блок SET індексатора
            // Перевіряємо, чи виникла помилка під час запису
            if (myShelf.ErrorCode > 0)
                sMessage += "\n 1 Книга не додана " + b1.Title + " код помилки " + myShelf.ErrorCode;
            else
                sMessage += "\n 1 Книга додана " + b1.Title;

            // КРОК 2: Додаємо b2 на місце [1]. Все ОК.
            myShelf[1] = b2;
            if (myShelf.ErrorCode > 0)
                sMessage += "\n 2 Книга не додана " + b2.Title + " код помилки " + myShelf.ErrorCode;
            else
                sMessage += "\n 2 Книга додана " + b2.Title;

            // КРОК 3: Додаємо b3 на місце [2]. Все ОК.
            myShelf[2] = b3;
            if (myShelf.ErrorCode > 0)
                sMessage += "\n 3 Книга не додана " + b3.Title + " код помилки " + myShelf.ErrorCode;
            else
                sMessage += "\n 3 Книга додана " + b3.Title;

            // КРОК 4: Додаємо b4_Error на місце [3].
            // Тут Рік = 500. Індексатор побачить це і поверне ErrorCode = 2.
            myShelf[3] = b4_Error;
            if (myShelf.ErrorCode > 0)
                sMessage += "\n 4 Книга не додана " + b4_Error.Title + " код помилки " + myShelf.ErrorCode; // Спрацює цей рядок
            else
                sMessage += "\n 4 Книга додана " + b4_Error.Title;

            // КРОК 5: Додаємо b5 на місце [4]. Все ОК.
            // (Місце [3] залишилось пустим, бо попередній запис не вдався, але ми пишемо на наступне [4])
            myShelf[4] = b5;
            if (myShelf.ErrorCode > 0)
                sMessage += "\n 5 Книга не додана " + b5.Title + " код помилки " + myShelf.ErrorCode;
            else
                sMessage += "\n 5 Книга додана " + b5.Title;

            // КРОК 6: Спробуємо записати книгу на місце [5].
            // Масив має розмір 5 (індекси 0-4). Індексу 5 не існує. ErrorCode буде 1.
            myShelf[5] = b6_Overflow;
            if (myShelf.ErrorCode > 0)
                sMessage += "\n 6 Книга не додана " + b6_Overflow.Title + " код помилки " + myShelf.ErrorCode; // Спрацює цей рядок
            else
                sMessage += "\n 6 Книга додана " + b6_Overflow.Title;

            // КРОК 7: Ще одна спроба з помилкою індексу [6]. ErrorCode буде 1.
            myShelf[6] = b6_Overflow;
            if (myShelf.ErrorCode > 0)
                sMessage += "\n 7 Книга не додана " + b6_Overflow.Title + " код помилки " + myShelf.ErrorCode; // Спрацює цей рядок
            else
                sMessage += "\n 7 Книга додана " + b6_Overflow.Title;


            // --- Вивід результатів на екран ---

            // Виводимо історію операцій у ліве вікно (label1)
            label1.Text = sMessage;

            // Формуємо вміст правого вікна (label2) — список реально записаних книг
            sMessage = "";
            // Проходимо циклом по всій полиці
            for (int i = 0; i < myShelf.Capacity; i++)
            {
                // myShelf[i] викликає блок GET індексатора
                // Перевіряємо Title != null, щоб не виводити пусті місця
                if (myShelf[i].Title != null)
                {
                    // Додаємо опис книги (використовується метод ToString(), який ми написали в структурі)
                    sMessage += "\n " + myShelf[i].ToString();
                }
            }
            // Виводимо список у праве вікно
            label2.Text = sMessage;
        }
    }
}