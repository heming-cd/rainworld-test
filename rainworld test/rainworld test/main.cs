using BepInEx;
using System;

namespace code_mod
{
    // 一般来说，直接将字符串输入 BepInPlugin 属性的构造函数被认为是不妥的。
    // 通过创建 const 字符串字段，依赖你 mod 的其他 mod 可以导入你 mod 的 DLL 文件，然后他们的代码就能直接引用你在这里放的数据！
    // 这能帮你的其他模组作者省下很多时间和头疼，将来也可能帮你省下不少钱。
    [BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
    public class main : BaseUnityPlugin
    {
        public const string PLUGIN_GUID = "he_ming.test"; // 这应该和modinfo.json里的ID一样！
        public const string PLUGIN_NAME = "测试"; // 这应该是你模组名称的一个人类可读版本。这用于日志文件，也用于显示哪些模组被加载。总体来说，把它和你的modinfo.json匹配也是个好主意。
        public const string PLUGIN_VERSION = "1.0.0"; // 这跟着语义版本控制（semantic versioning）展开。更多信息，请参见https://semver.org/ - again, match what you have in modinfo.json
        // 这应该不用多说，但为了让其他模组作者受益，这个类*和*这些const字符串必须是公开的。
        public bool isInit;

        private void OnEnable()
        {
            // 这个功能是在模组加载时调用的。

            if (isInit) // 如果模组已初始化，请从子程序返回。
                return; // 这样做是为了避免在使用 RainReloader 等工具热重载代码后，再次重复订阅被挂钩函数。
            isInit = true;

            // 将你的 PlayerUpdateHook 订阅到 Player.Update 方法中
            On.Player.Update += PlayerUpdateHook;
        }
        public void OnDisable()
        {
            /* This is called when the mod is unloaded.
            * 由于这只能通过热装填工具实现，这样做纯粹是为了确保与它们的兼容性。
             */

            if (!isInit) // 如果初始化过程中出现错误，则可能是错误的。
                return;
            isInit = false;

            // 从 Player.Update 中取消订阅 PlayerUpdateHook，确保禁用模组后不会有任何影响
            On.Player.Update -= PlayerUpdateHook;
        }
        void PlayerUpdateHook(On.Player.orig_Update orig, Player self, bool eu)
        {
            // 每当游戏调用 Player.Update 时，它都会绕到你的代码中。
            // 玩家更新时，你能做任何需要发生的事情。

            orig(self, eu); // 然后，用这个来告诉游戏现在需要运行正常代码（以及其他模组的钩子）。

            // 而且，你也可以选择在原文之后加入更多代码
            // 一般来说，你最好尽量打电话给 OLIG
            // 如果你跳过调用原版，这会阻止其他模组运行自己的钩子
            // 而且它还能阻止游戏出现原版的行为。
        }
    }
}