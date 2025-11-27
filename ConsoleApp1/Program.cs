using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HiringAndBookingDemo
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== DEMO: Процесс найма и бронирования ===\n");

            var hiring = new HiringProcess();
            await hiring.RunAsync();

            var booking = new BookingProcess();
            await booking.RunAsync();
        }
    }

    // ===============================
    // ======= HIRING PROCESS ========
    // ===============================

    class HiringProcess
    {
        public async Task RunAsync()
        {
            Console.WriteLine("\n--- Hiring process demo ---");

            var vacancy = new Vacancy { Title = "Разработчик" };

            if (!ValidateVacancy(vacancy))
            {
                Console.WriteLine("Вакансия требует доработки. Уведомление отправлено руководителю.");
                return;
            }

            Console.WriteLine("Вакансия утверждена и опубликована.");

            var candidates = new List<Candidate>
            {
                new Candidate { Name = "Алексей", Fit = true },
                new Candidate { Name = "Ирина", Fit = false }
            };

            foreach (var c in candidates)
            {
                Console.WriteLine($"\nПроверка анкеты: {c.Name}");

                if (!c.Fit)
                {
                    Console.WriteLine($"Анкета {c.Name} отклонена HR.");
                    continue;
                }

                Console.WriteLine($"{c.Name} приглашён на первичное интервью...");

                bool hrOk = await ConductHrInterview(c);
                bool techOk = ConductTechInterview(c);

                if (hrOk && techOk)
                {
                    Console.WriteLine($"{c.Name} прошёл собеседования и получает оффер.");
                    Console.WriteLine("Добавление в БД + уведомление IT.");
                }
                else
                {
                    Console.WriteLine($"{c.Name} получил отказ.");
                }
            }
        }

        bool ValidateVacancy(Vacancy v) => !string.IsNullOrWhiteSpace(v.Title);

        Task<bool> ConductHrInterview(Candidate c)
        {
            Console.WriteLine("HR интервью прошло успешно.");
            return Task.FromResult(true);
        }

        bool ConductTechInterview(Candidate c)
        {
            Console.WriteLine("Техническое интервью успешно.");
            return true;
        }
    }

    class Vacancy
    {
        public string Title { get; set; }
    }

    class Candidate
    {
        public string Name { get; set; }
        public bool Fit { get; set; }
    }

    // ===============================
    // ===== BOOKING PROCESS =========
    // ===============================

    class BookingProcess
    {
        public async Task RunAsync()
        {
            Console.WriteLine("\n--- Booking process demo ---");

            bool available = CheckAvailability(DateTime.Today.AddDays(7));

            if (!available)
            {
                Console.WriteLine("Площадка недоступна. Клиенту предложены альтернативы.");
                return;
            }

            Console.WriteLine("Площадка доступна. Запуск платежа...");

            bool paymentResult = await PaymentGateway.ChargeAsync(10000);

            if (!paymentResult)
            {
                Console.WriteLine("Платёж отклонён. Клиенту предложено повторить оплату.");
                return;
            }

            Console.WriteLine("Платёж успешен!");
            Console.WriteLine("Бронирование подтверждено. Администратор и подрядчики уведомлены.");
        }

        bool CheckAvailability(DateTime date)
        {
            // Симуляция: площадка всегда доступна
            return true;
        }
    }

    static class PaymentGateway
    {
        public static Task<bool> ChargeAsync(decimal amount)
        {
            // Симуляция успешного платежа
            Console.WriteLine($"Платёж {amount} тенге... OK");
            return Task.FromResult(true);
        }
    }
}
