namespace DesktopPetOrHuman;

internal static class AppDialogue
{
    public static string For(string characterKey, AppWatchEvent watchEvent)
    {
        return watchEvent.Action == AppWatchAction.Closed
            ? ForClose(characterKey, watchEvent.App)
            : ForOpen(characterKey, watchEvent.App);
    }

    public static string ForOpen(string characterKey, AppLaunch launch)
    {
        var app = launch.DisplayName;
        return launch.Kind switch
        {
            AppKind.Browser => Browser(characterKey, app),
            AppKind.Code => Code(characterKey, app),
            AppKind.Office => Office(characterKey, app),
            AppKind.Chat => Chat(characterKey, app),
            AppKind.Music => Music(characterKey, app),
            AppKind.Video => Video(characterKey, app),
            AppKind.Game => Game(characterKey, app),
            AppKind.Note => Note(characterKey, app),
            AppKind.Terminal => Terminal(characterKey, app),
            AppKind.Utility => Utility(characterKey, app),
            _ => Generic(characterKey, app)
        };
    }

    private static string Browser(string key, string app) => key switch
    {
        "miaobaibai" => $"喵～打開{app}了",
        "miaobubu" => $"布布看到{app}！要看什麼",
        "fengxiong" => $"{app}開了，先把正事查完",
        "tuge" => $"{app}開了！今天查什麼",
        "yamei" => $"你開了{app}，慢慢看喔",
        "yumei" => $"游進{app}看看～",
        "gugugaga" => $"ググ！{app}打開了",
        _ => $"你打開了{app}"
    };

    private static string Code(string key, string app) => key switch
    {
        "miaobaibai" => $"白白陪你寫程式喔",
        "miaobubu" => $"布布看你敲鍵盤！",
        "fengxiong" => $"{app}開了，慢慢寫別爆肝",
        "tuge" => $"{app}！今天也要一次過",
        "yamei" => $"寫程式記得休息喔",
        "yumei" => $"程式像海浪，一波一波寫",
        "gugugaga" => $"ガガ，開始寫 code 了",
        _ => $"你打開了{app}"
    };

    private static string Office(string key, string app) => key switch
    {
        "miaobaibai" => $"要辦公了嗎？白白陪著",
        "miaobubu" => $"{app}！布布當你秘書",
        "fengxiong" => $"{app}開了，一份一份來",
        "tuge" => $"{app}開了！今天也超有效率",
        "yamei" => $"慢慢做{app}，別急",
        "yumei" => $"文件像潮水，一頁一頁來",
        "gugugaga" => $"ググ，{app}辦公時間",
        _ => $"你打開了{app}"
    };

    private static string Chat(string key, string app) => key switch
    {
        "miaobaibai" => $"有人找你了嗎？",
        "miaobubu" => $"{app}亮了！誰找布布的主人",
        "fengxiong" => $"{app}開了，回完再忙",
        "tuge" => $"{app}！我先不當電燈泡",
        "yamei" => $"有訊息的話，溫柔回喔",
        "yumei" => $"海的另一邊有人叫你",
        "gugugaga" => $"ガガ，{app}有人說話",
        _ => $"你打開了{app}"
    };

    private static string Music(string key, string app) => key switch
    {
        "miaobaibai" => $"放歌了喵～白白搖尾巴",
        "miaobubu" => $"音樂！布布要跟著跳",
        "fengxiong" => $"有音樂比較能專心",
        "tuge" => $"BGM 開了！狀態拉滿",
        "yamei" => $"輕輕放音樂，心情會好",
        "yumei" => $"像海浪的節奏～",
        "gugugaga" => $"ググガガ～放歌了",
        _ => $"你打開了{app}"
    };

    private static string Video(string key, string app) => key switch
    {
        "miaobaibai" => $"要看影片嗎？白白也可以看",
        "miaobubu" => $"影片時間！布布坐好了",
        "fengxiong" => $"看一下就好，記得休息眼睛",
        "tuge" => $"{app}啟動！不要一直看廣告",
        "yamei" => $"看影片也要眨眼喔",
        "yumei" => $"螢幕裡也有一片海",
        "gugugaga" => $"ガガ，要看片了",
        _ => $"你打開了{app}"
    };

    private static string Game(string key, string app) => key switch
    {
        "miaobaibai" => $"要玩{app}了？記得休息喵",
        "miaobubu" => $"遊戲！布布幫你加油",
        "fengxiong" => $"玩一下可以，別太晚",
        "tuge" => $"{app}！上了就別坑隊友",
        "yamei" => $"玩歸玩，別熬夜喔",
        "yumei" => $"去冒險吧，我會在岸邊等",
        "gugugaga" => $"ググ！要去冒險了",
        _ => $"你打開了{app}"
    };

    private static string Note(string key, string app) => key switch
    {
        "miaobaibai" => $"要記什麼嗎？白白看著",
        "miaobubu" => $"{app}！布布想貼小貼紙",
        "fengxiong" => $"{app}開了，想到就寫",
        "tuge" => $"{app}！重點畫起來",
        "yamei" => $"慢慢寫，字漂亮一點",
        "yumei" => $"把心事寫在貝殼上",
        "gugugaga" => $"ググ，要寫字了",
        _ => $"你打開了{app}"
    };

    private static string Terminal(string key, string app) => key switch
    {
        "miaobaibai" => $"黑黑的視窗…白白有點怕",
        "miaobubu" => $"好多字！布布看不懂",
        "fengxiong" => $"終端機開了，小心別下錯指令",
        "tuge" => $"終端機！今天一次跑過",
        "yamei" => $"慢慢打指令，別急",
        "yumei" => $"深海一樣的黑畫面呢",
        "gugugaga" => $"ガガ，黑窗口出現了",
        _ => $"你打開了{app}"
    };

    private static string Utility(string key, string app) => key switch
    {
        "miaobaibai" => $"打開{app}了喵",
        "miaobubu" => $"{app}！布布也要玩",
        "fengxiong" => $"{app}，用完就好",
        "tuge" => $"{app}！速戰速決",
        "yamei" => $"你開了{app}喔",
        "yumei" => $"{app}漂過來了",
        "gugugaga" => $"ググ，{app}出現了",
        _ => $"你打開了{app}"
    };

    private static string Generic(string key, string app) => key switch
    {
        "miaobaibai" => $"你打開了{app}喵",
        "miaobubu" => $"新程式！{app}",
        "fengxiong" => $"看到你打開{app}了",
        "tuge" => $"{app}登場！",
        "yamei" => $"你開了{app}呢",
        "yumei" => $"撲通，{app}游過來了",
        "gugugaga" => $"ガガ，{app}打開了",
        _ => $"你打開了{app}"
    };

    private static string ForClose(string characterKey, AppLaunch launch)
    {
        var app = launch.DisplayName;
        return launch.Kind switch
        {
            AppKind.Browser => CloseBrowser(characterKey, app),
            AppKind.Code => CloseCode(characterKey, app),
            AppKind.Office => CloseOffice(characterKey, app),
            AppKind.Chat => CloseChat(characterKey, app),
            AppKind.Music => CloseMusic(characterKey, app),
            AppKind.Video => CloseVideo(characterKey, app),
            AppKind.Game => CloseGame(characterKey, app),
            AppKind.Note => CloseNote(characterKey, app),
            AppKind.Terminal => CloseTerminal(characterKey, app),
            AppKind.Utility => CloseUtility(characterKey, app),
            _ => CloseGeneric(characterKey, app)
        };
    }

    private static string CloseBrowser(string key, string app) => key switch
    {
        "miaobaibai" => $"{app}關掉了喵",
        "miaobubu" => $"不看{app}了？布布還想逛",
        "fengxiong" => $"{app}關了，別滑太晚",
        "tuge" => $"{app}關掉！下一件",
        "yamei" => $"{app}關掉了，眼睛會舒服一點",
        "yumei" => $"游出{app}了～",
        "gugugaga" => $"ググ，{app}關掉了",
        _ => $"你關掉了{app}"
    };

    private static string CloseCode(string key, string app) => key switch
    {
        "miaobaibai" => $"寫完了嗎？白白看你關了",
        "miaobubu" => $"不敲鍵盤了？布布鼓掌",
        "fengxiong" => $"{app}關了，記得有存檔",
        "tuge" => $"{app}收工！今天也有產出",
        "yamei" => $"不寫了就休息喔",
        "yumei" => $"這一波程式寫完了",
        "gugugaga" => $"ガガ，code 收起來了",
        _ => $"你關掉了{app}"
    };

    private static string CloseOffice(string key, string app) => key switch
    {
        "miaobaibai" => $"{app}收起來了，辛苦了",
        "miaobubu" => $"秘書布布宣布：{app}下班",
        "fengxiong" => $"{app}關了，今天也夠了",
        "tuge" => $"{app}收工！效率讚",
        "yamei" => $"辦公告一段落了喔",
        "yumei" => $"文件退潮了，喘口氣",
        "gugugaga" => $"ググ，{app}下班了",
        _ => $"你關掉了{app}"
    };

    private static string CloseChat(string key, string app) => key switch
    {
        "miaobaibai" => $"{app}關掉了，等等再回也行",
        "miaobubu" => $"不聊天了？布布陪你",
        "fengxiong" => $"{app}關了，少被訊息拉走",
        "tuge" => $"{app}關掉，別再已讀不回了",
        "yamei" => $"聊天先停，好好休息",
        "yumei" => $"對岸暫時沒人叫你了",
        "gugugaga" => $"ガガ，{app}不說話了",
        _ => $"你關掉了{app}"
    };

    private static string CloseMusic(string key, string app) => key switch
    {
        "miaobaibai" => $"歌停了…有點安靜喵",
        "miaobubu" => $"音樂沒了，布布還想跳",
        "fengxiong" => $"音樂關了，世界突然很靜",
        "tuge" => $"BGM 關掉，下一場！",
        "yamei" => $"音樂停了，靜靜也好",
        "yumei" => $"海浪聲也跟著停了",
        "gugugaga" => $"ググ…歌沒了",
        _ => $"你關掉了{app}"
    };

    private static string CloseVideo(string key, string app) => key switch
    {
        "miaobaibai" => $"影片看完了嗎？",
        "miaobubu" => $"不看了？布布還沒看夠",
        "fengxiong" => $"{app}關了，記得眨眨眼",
        "tuge" => $"{app}關掉！別被片尾拖住",
        "yamei" => $"不看了就讓眼睛休息",
        "yumei" => $"螢幕裡的海退潮了",
        "gugugaga" => $"ガガ，片片結束了",
        _ => $"你關掉了{app}"
    };

    private static string CloseGame(string key, string app) => key switch
    {
        "miaobaibai" => $"不玩{app}了？下次再加油",
        "miaobubu" => $"遊戲關了，布布幫你慶功",
        "fengxiong" => $"{app}關了，去睡覺比較實在",
        "tuge" => $"{app}下了！下把再衝",
        "yamei" => $"不玩了就早點休息喔",
        "yumei" => $"冒險的人回到岸上了",
        "gugugaga" => $"ググ，冒險結束了",
        _ => $"你關掉了{app}"
    };

    private static string CloseNote(string key, string app) => key switch
    {
        "miaobaibai" => $"筆記本收好了喵",
        "miaobubu" => $"{app}闔上，貼紙也收好",
        "fengxiong" => $"{app}關了，寫過就好",
        "tuge" => $"{app}收！重點帶走",
        "yamei" => $"寫完就闔上囉",
        "yumei" => $"貝殼蓋起來了",
        "gugugaga" => $"ググ，字寫完了",
        _ => $"你關掉了{app}"
    };

    private static string CloseTerminal(string key, string app) => key switch
    {
        "miaobaibai" => $"黑視窗關掉了，白白比較安心",
        "miaobubu" => $"字字不見了，布布鬆口氣",
        "fengxiong" => $"終端機關了，應該沒下錯吧",
        "tuge" => $"終端機收工！希望是綠的",
        "yamei" => $"指令視窗關了喔",
        "yumei" => $"深海視窗合起來了",
        "gugugaga" => $"ガガ，黑窗口關掉了",
        _ => $"你關掉了{app}"
    };

    private static string CloseUtility(string key, string app) => key switch
    {
        "miaobaibai" => $"{app}用完囉",
        "miaobubu" => $"{app}收起來，布布看過了",
        "fengxiong" => $"{app}關了，剛好",
        "tuge" => $"{app}解決！下一件",
        "yamei" => $"{app}用完了喔",
        "yumei" => $"{app}漂走了",
        "gugugaga" => $"ググ，{app}不見了",
        _ => $"你關掉了{app}"
    };

    private static string CloseGeneric(string key, string app) => key switch
    {
        "miaobaibai" => $"你關掉了{app}喵",
        "miaobubu" => $"{app}掰掰！",
        "fengxiong" => $"看到你關掉{app}了",
        "tuge" => $"{app}下場！",
        "yamei" => $"你關掉{app}了呢",
        "yumei" => $"{app}游走了",
        "gugugaga" => $"ガガ，{app}關掉了",
        _ => $"你關掉了{app}"
    };
}
