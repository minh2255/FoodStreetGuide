using MobileApp.Core.Interfaces;

namespace MobileApp.Views;

public partial class MapPage : ContentPage
{
    private readonly ITtsService _tts;
    private readonly IAudioQueueService _queue;

    // Dữ liệu POI tạm thời
    private readonly Dictionary<string, string> _poiTexts = new()
    {
        { "poi_001", "Chào mừng bạn đến với Quán Phở Bà Dậu. Quán được thành lập từ năm 1970 với công thức phở bò truyền thống." },
        { "poi_002", "Bánh Mì Hùng là địa điểm nổi tiếng nhất phố với hơn 30 năm kinh nghiệm làm bánh mì đặc sản." },
        { "poi_003", "Chè Bà Ba phục vụ các loại chè truyền thống Nam Bộ được nấu theo công thức gia truyền." }
    };

    public MapPage(ITtsService tts, IAudioQueueService queue)
    {
        InitializeComponent();
        _tts = tts;
        _queue = queue;
    }

    private async void OnPoiClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is string poiID)
        {
            StatusLabel.Text = "⏳ Đang chuẩn bị thuyết minh...";

            await _queue.PlayAsync(poiID, async () =>
            {
                var text = _poiTexts[poiID];
                StatusLabel.Text = $"🔊 Đang phát: {poiID}";

                await _tts.GetAudioUrlAsync(poiID, text, "vi");

                StatusLabel.Text = "✅ Phát xong!";
            });
        }
    }
}



