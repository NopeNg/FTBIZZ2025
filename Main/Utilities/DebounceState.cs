namespace Main.Utilities
{
    public class DebounceState
    {
        public CancellationTokenSource? Cts { get; set; }
        public readonly TimeSpan Duration;

        public DebounceState(TimeSpan duration)
        {
            Duration = duration;
        }

        // ✨ Khắc phục: Bỏ tham số 'state', phương thức hoạt động trên 'this' (thể hiện hiện tại)
        public async Task DebounceAndExecute(Func<Task> actionToExecute)
        {
            // 1. Hủy request trước (dùng trường Cts của thể hiện này)
            this.Cts?.Cancel();

            // 2. Tạo request mới và lưu tham chiếu
            this.Cts = new CancellationTokenSource();
            var token = this.Cts.Token;
            var currentCts = this.Cts; // Lưu bản sao cục bộ để kiểm tra trong finally

            try
            {
                // 3. Chờ độ trễ (dùng trường Duration của thể hiện này)
                await Task.Delay(this.Duration, token);

                if (!token.IsCancellationRequested)
                {
                    // Thực thi hành động truyền vào
                    await actionToExecute();
                }
            }
            catch (TaskCanceledException)
            {
                // Ngoại lệ mong muốn, không làm gì cả
            }
            finally
            {
                // 4. Kiểm tra và Dispose an toàn
                // So sánh bản sao cục bộ (currentCts) với trường Cts của thể hiện hiện tại (this.Cts)
                if (currentCts == this.Cts)
                {
                    currentCts.Dispose();
                    this.Cts = null;
                }
            }
        }
    }
}
