using System;
using System.Threading;
using VkNet;
using VkNet.Enums;
using VkNet.Enums.SafetyEnums;
using VkNet.Model;
using VkNet.Model.RequestParams; // В версии 1.67.0 это пространство имен работает

namespace VKBot
{
    class Program
    {
        static void Main(string[] args)
        {
            var api = new VkApi();

            // Авторизация (вставьте свой токен)
            api.Authorize(new ApiAuthParams
            {
                AccessToken = "vk1.a.LvTKu0rwbCu4_ca9iobjC4MhFDxADtiDqRLE6U35tAy1kb1o30r81kji-53Wac9jcVW4uMRW7wVbziOX0Iz4zUlxQlHotqhoXUS-6creEza5_7IykqFxRj9U297mjAR2rBYf6jcl62eY9HInIpcYUXwTURqdtr475DiXoHcxGcQfS8ibJtqrJIg4_b0LVXdxrROecuVUY_7o-RWWMEJ0og"
            });

            // 1. Получаем адрес сервера Long Poll и ключ
            var server = api.Groups.GetLongPollServer(243860119);

            // В версии 1.67.0 Ts имеет тип string
            string ts = server.Ts;

            Console.WriteLine("Бот запущен (VkNet 1.67.0)...");

            // 2. Бесконечный цикл получения событий
            while (true)
            {
                try
                {
                    // Используем встроенный метод VkNet
                    var poll = api.Groups.GetBotsLongPollHistory(
                        new BotsLongPollHistoryParams()
                        {
                            Server = server.Server,
                            Key = server.Key,
                            Ts = ts,          // Передаем string
                            Wait = 25
                        });

                    // Обновляем ts для следующей итерации
                    ts = poll.Ts;

                    if (poll.Updates == null) continue;

                    foreach (var update in poll.Updates)
                    {
                        // Проверяем тип события
                        if (update.Type == GroupUpdateType.MessageNew)
                        {
                            // Получаем сообщение
                            var msg = update.MessageNew.Message;

                            if (msg != null && !string.IsNullOrEmpty(msg.Text))
                            {
                                // Отправляем эхо-ответ
                                api.Messages.Send(new MessagesSendParams
                                {
                                    PeerId = msg.PeerId,
                                    Message = $"Эхо: {msg.Text}",
                                    RandomId = new Random().Next(1, int.MaxValue)
                                });
                                Console.WriteLine($"Ответил: {msg.Text}");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                    Thread.Sleep(5000); // Пауза при ошибке
                }
            }
        }
    }
}