using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public sealed class Task29_Factory : TaskBase
{
    public Task29_Factory() : base(
        "29. Паттерн «Фабрика» (уведомления)",
        "Реализовать фабрику уведомлений.",
        "INotification с Send(string message)",
        "EmailNotification, SmsNotification, PushNotification",
        "NotificationFactory.Create(NotificationType type)",
        "enum NotificationType { Email, Sms, Push }")
    {
    }

    public override void Run()
    {
        foreach (NotificationType type in Enum.GetValues(typeof(NotificationType)))
        {
            INotification notification = NotificationFactory.Create(type);
            notification.Send($"Тестовое сообщение для {type}");
        }
    }

    private interface INotification
    {
        void Send(string message);
    }

    private sealed class EmailNotification : INotification
    {
        public void Send(string message) => Console.WriteLine($"Email: {message}");
    }

    private sealed class SmsNotification : INotification
    {
        public void Send(string message) => Console.WriteLine($"SMS: {message}");
    }

    private sealed class PushNotification : INotification
    {
        public void Send(string message) => Console.WriteLine($"Push: {message}");
    }

    private enum NotificationType
    {
        Email,
        Sms,
        Push
    }

    private static class NotificationFactory
    {
        public static INotification Create(NotificationType type)
        {
            switch (type)
            {
                case NotificationType.Email: return new EmailNotification();
                case NotificationType.Sms: return new SmsNotification();
                case NotificationType.Push: return new PushNotification();
                default: throw new ArgumentOutOfRangeException(nameof(type));
            }
        }
    }
}
