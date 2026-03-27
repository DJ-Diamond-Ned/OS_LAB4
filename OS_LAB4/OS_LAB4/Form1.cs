using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace OS_LAB4
{
    public partial class Form1 : Form // Объявление класса главной формы
    {
        // Константа: базовый номер для пользовательских сообщений Windows
        private const int WM_USER = 0x0400;
        // Константа: уникальный номер нашего сообщения для обновления счетчика
        private const int WM_UPDATE_COUNTER = WM_USER + 1;

        // Перечисление: числовые значения приоритетов потоков для Windows API
        private enum ThreadPriorityLevel : int
        {
            THREAD_PRIORITY_LOWEST = -2, // Самый низкий приоритет
            THREAD_PRIORITY_BELOW_NORMAL = -1, // Ниже среднего
            THREAD_PRIORITY_NORMAL = 0, // Нормальный (стандартный)
            THREAD_PRIORITY_ABOVE_NORMAL = 1, // Выше среднего
            THREAD_PRIORITY_HIGHEST = 2 // Самый высокий
        }

        // WinAPI: Функция для создания системного потока в адресном пространстве процесса
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr CreateThread(IntPtr lpThreadAttributes, uint dwStackSize, ThreadStartRoutine lpStartAddress, IntPtr lpParameter, uint dwCreationFlags, out uint lpThreadId);

        // WinAPI: Функция для временной приостановки выполнения потока (пауза)
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern uint SuspendThread(IntPtr hThread);

        // WinAPI: Функция для возобновления работы приостановленного потока (снятие с паузы)
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern uint ResumeThread(IntPtr hThread);

        // WinAPI: Функция для принудительного завершения работы потока (стоп)
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool TerminateThread(IntPtr hThread, uint dwExitCode);

        // WinAPI: Функция для динамической смены приоритета потока в реальном времени
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetThreadPriority(IntPtr hThread, int nPriority);

        // WinAPI: Функция для перевода потока в состояние ожидания (пауза в выполнении кода)
        [DllImport("kernel32.dll")]
        private static extern void Sleep(uint dwMilliseconds);

        // WinAPI: Функция для закрытия дескриптора (освобождения ресурсов ОС)
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        // WinAPI: Функция для отправки сообщения в очередь сообщений окна (обмен информацией)
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        // Объявление типа делегата, соответствующего сигнатуре функции потока WinAPI
        private delegate uint ThreadStartRoutine(IntPtr lpParam);

        // Список для хранения указателей (IntPtr) на созданные дочерние потоки
        private List<IntPtr> threadHandles = new List<IntPtr>();
        // Хранение делегата в переменной класса, чтобы защитить его от удаления сборщиком мусора
        private ThreadStartRoutine threadDelegate;

        public Form1() // Конструктор формы
        {
            InitializeComponent(); // Метод инициализации компонентов (кнопок, меток) интерфейса
            threadDelegate = new ThreadStartRoutine(ChildThreadProc); // Инициализация делегата функцией потока
            cmbPriority.SelectedIndex = 2; // Установка значения "Normal" в выпадающем списке по умолчанию
        }

        // Тело дочернего потока: выполняется параллельно главному потоку
        private uint ChildThreadProc(IntPtr lpParam)
        {
            int counter = 0; // Локальная переменная-счетчик
            while (true) // Бесконечный цикл работы дочернего потока
            {
                counter++; // Инкремент (увеличение) счетчика
                // Передача данных: отправляем текущее число в главное окно через WinAPI SendMessage
                SendMessage(this.Handle, WM_UPDATE_COUNTER, (IntPtr)counter, IntPtr.Zero);

                Sleep(100); // Приостановка выполнения текущего потока на 100 миллисекунд
            }
        }

        // Переопределение системного метода обработки сообщений окна
        protected override void WndProc(ref Message m)
        {
            // Проверка: если пришедшее сообщение — это наше сообщение обновления счетчика
            if (m.Msg == WM_UPDATE_COUNTER)
            {
                int counterValue = m.WParam.ToInt32(); // Извлечение значения счетчика из параметра wParam
                lblCounter.Text = $"Счетчик: {counterValue}"; // Обновление текста в интерфейсе (Label)
            }
            base.WndProc(ref m); // Вызов стандартной обработки остальных сообщений Windows
        }

        // Обработчик события клика по кнопке "Старт"
        private void btnStart_Click(object sender, EventArgs e)
        {
            uint threadId; // Переменная для получения идентификатора нового потока
            // Вызов WinAPI для создания нового потока и получения его дескриптора (Handle)
            IntPtr hThread = CreateThread(IntPtr.Zero, 0, threadDelegate, IntPtr.Zero, 0, out threadId);
            if (hThread != IntPtr.Zero) // Если поток был успешно создан
            {
                threadHandles.Add(hThread); // Добавление дескриптора в список активных потоков
                UpdatePriority(hThread); // Установка приоритета для нового потока из настроек интерфейса
                MessageBox.Show($"Поток {threadId} запущен"); // Показ уведомления пользователю
            }
        }

        // Обработчик события клика по кнопке "Пауза"
        private void btnPause_Click(object sender, EventArgs e)
        {
            // Если список содержит дескрипторы потоков
            if (threadHandles.Count > 0)
                // Приостановить выполнение последнего созданного потока через WinAPI
                SuspendThread(threadHandles[threadHandles.Count - 1]);
        }

        // Обработчик события клика по кнопке "Возобновить"
        private void btnResume_Click(object sender, EventArgs e)
        {
            // Если список содержит дескрипторы потоков
            if (threadHandles.Count > 0)
                // Продолжить выполнение последнего созданного потока через WinAPI
                ResumeThread(threadHandles[threadHandles.Count - 1]);
        }

        // Обработчик события клика по кнопке "Стоп"
        private void btnStop_Click(object sender, EventArgs e)
        {
            // Если в списке есть хотя бы один поток
            if (threadHandles.Count > 0)
            {
                // Получение дескриптора последнего потока в списке
                IntPtr lastThread = threadHandles[threadHandles.Count - 1];
                // Немедленное принудительное уничтожение потока через WinAPI
                TerminateThread(lastThread, 0);
                // Освобождение ресурсов (закрытие дескриптора) в операционной системе
                CloseHandle(lastThread);
                // Удаление дескриптора из списка управления программой
                threadHandles.RemoveAt(threadHandles.Count - 1);
                // Информирование пользователя в интерфейсе
                lblCounter.Text = "Поток остановлен";
            }
        }

        // Обработчик изменения выбора в выпадающем списке приоритетов
        private void cmbPriority_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Если есть активные потоки
            if (threadHandles.Count > 0)
            {
                // Обновить приоритет последнего потока без его остановки
                UpdatePriority(threadHandles[threadHandles.Count - 1]);
            }
        }

        // Вспомогательный метод для применения выбранного приоритета к потоку
        private void UpdatePriority(IntPtr hThread)
        {
            int priority = 0; // Инициализация переменной значения приоритета
            // Выбор константы приоритета в зависимости от выбранного индекса в ComboBox
            switch (cmbPriority.SelectedIndex)
            {
                case 0: priority = (int)ThreadPriorityLevel.THREAD_PRIORITY_LOWEST; break; // Самый низкий
                case 1: priority = (int)ThreadPriorityLevel.THREAD_PRIORITY_BELOW_NORMAL; break; // Пониженный
                case 2: priority = (int)ThreadPriorityLevel.THREAD_PRIORITY_NORMAL; break; // Обычный
                case 3: priority = (int)ThreadPriorityLevel.THREAD_PRIORITY_ABOVE_NORMAL; break; // Повышенный
                case 4: priority = (int)ThreadPriorityLevel.THREAD_PRIORITY_HIGHEST; break; // Самый высокий
            }
            // Вызов WinAPI для динамического применения нового приоритета к потоку
            SetThreadPriority(hThread, priority);
        }

        // Обработчик события клика по кнопке "Клонировать"
        private void btnClone_Click(object sender, EventArgs e)
        {
            // Повторный вызов логики кнопки "Старт" для создания еще одного дочернего потока
            btnStart_Click(sender, e);
        }
    }
}
