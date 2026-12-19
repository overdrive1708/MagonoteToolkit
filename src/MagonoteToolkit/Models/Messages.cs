using CommunityToolkit.Mvvm.Messaging;

namespace MagonoteToolkit.Models
{
    /// <summary>
    /// メッセージクラス
    /// </summary>
    internal class Messages
    {
        /// <summary>
        /// 進捗情報変更通知メッセージ
        /// </summary>
        public class ProgressInfoChangeMessage
        {
            /// <summary>
            /// 最大値
            /// </summary>
            public int ProgressMaximum { get; set; }

            /// <summary>
            /// 現在値
            /// </summary>
            public int ProgressValue { get; set; }

            /// <summary>
            /// 進捗不定フラグ
            /// </summary>
            public bool IsProgressIndeterminate { get; set; }

            /// <summary>
            /// 進捗メッセージ
            /// </summary>
            public string ProgressMessage { get; set; }
        }

        /// <summary>
        /// 進捗情報変更メッセージ送信処理(クリア)
        /// </summary>
        public static void SendProgressInfoChangeMessageClear()
        {
            ProgressInfoChangeMessage message = new()
            {
                ProgressMaximum = 1,
                ProgressValue = 0,
                IsProgressIndeterminate = false,
                ProgressMessage = string.Empty
            };
            _ = WeakReferenceMessenger.Default.Send(message);
        }

        /// <summary>
        /// 進捗情報変更メッセージ送信処理(処理中：進捗率不定)
        /// </summary>
        /// <param name="progressMessage">進捗メッセージ</param>
        public static void SendProgressInfoChangeMessageProcessingIndeterminate(string progressMessage)
        {
            ProgressInfoChangeMessage message = new()
            {
                ProgressMaximum = 1,
                ProgressValue = 0,
                IsProgressIndeterminate = true,
                ProgressMessage = progressMessage
            };
            _ = WeakReferenceMessenger.Default.Send(message);
        }

        /// <summary>
        /// 進捗情報変更メッセージ送信処理(処理中)
        /// </summary>
        /// <param name="progressMaximum">最大値</param>
        /// <param name="progressValue">現在値</param>
        /// <param name="progressMessage">進捗メッセージ</param>
        public static void SendProgressInfoChangeMessageProcessing(int progressMaximum, int progressValue, string progressMessage)
        {
            ProgressInfoChangeMessage message = new()
            {
                ProgressMaximum = progressMaximum,
                ProgressValue = progressValue,
                IsProgressIndeterminate = false,
                ProgressMessage = progressMessage
            };
            _ = WeakReferenceMessenger.Default.Send(message);
        }

        /// <summary>
        /// 進捗情報変更メッセージ送信処理(処理完了)
        /// </summary>
        /// <param name="progressMessage">進捗メッセージ</param>
        public static void SendProgressInfoChangeMessageComplete(string progressMessage)
        {
            ProgressInfoChangeMessage message = new()
            {
                ProgressMaximum = 1,
                ProgressValue = 0,
                IsProgressIndeterminate = false,
                ProgressMessage = progressMessage
            };
            _ = WeakReferenceMessenger.Default.Send(message);
        }

        /// <summary>
        /// 進捗情報変更メッセージ送信処理(進捗メッセージ通知)
        /// </summary>
        /// <param name="progressMessage">進捗メッセージ</param>
        public static void SendProgressInfoChangeMessageNotify(string progressMessage)
        {
            ProgressInfoChangeMessage message = new()
            {
                ProgressMaximum = 1,
                ProgressValue = 0,
                IsProgressIndeterminate = false,
                ProgressMessage = progressMessage
            };
            _ = WeakReferenceMessenger.Default.Send(message);
        }
    }
}
