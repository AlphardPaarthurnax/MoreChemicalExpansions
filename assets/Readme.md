# 更多化学扩展

本模组可以单独启用。每次容器温度更新时，它按优先级调用原版的 22 个反应函数。原版优先级从 100 到 2200，间隔为 100。例如，优先级 150 排在第一个和第二个原版反应之间。相同优先级按注册先后执行。空容器跳过整轮，反应返回值之和大于零时触发一次液体更新。

反应派发期间，`GetTagReadonly(string)` 返回当前标签。回调只能读取这个对象，写入请用 `GameItem.ModifyTag`，也请勿把只读对象保留到回调结束后。派发之外仍由游戏返回副本。

## 注册配方和液体

本项目内直接调用 `ChemRegistry.RegisterSimple` 或 `ChemRegistry.RegisterLiquid`。其他模组可在清单中声明 `<Prerequisites><Mod>more_chemical_expansions</Mod></Prerequisites>`，再用游戏自带的 `ModHelper.Lookup` 获取同名委托。注册和注销均在游戏主线程执行。

```csharp
const string framework = "more_chemical_expansions";
var register = ModHelper.Lookup<Func<string, int, string, Func<GameItem, bool>, Func<GameItem, int>, bool>>(
    framework, "RegisterSimple");
bool added = register("my_mod.my_reaction", 2250, "my_mod", AppliesTo, Apply);
```

`AppliesTo(GameItem)` 返回该容器是否适用，也可以传入 `null` 让每个非空容器都尝试反应。`Apply(GameItem)` 返回变化量，未发生反应时返回 0。请检查注册结果，重复的 ID 或缺少必要参数会返回 `false`。在回调中注册的反应从下一轮开始执行。

| 服务名 | Lookup 的委托类型 | 用途 |
| --- | --- | --- |
| `RegisterSimple` | `Func<string, int, string, Func<GameItem, bool>, Func<GameItem, int>, bool>` | 注册反应 ID、优先级、所属模组 ID、适用条件和处理函数 |
| `RegisterLiquid` | `Func<Liquid, string, bool>` | 在启动的 `OnEnable` 阶段注册液体。自动补齐缺失的成分标签，并将正代谢率液体加入可摄入列表 |
| `UnregisterOwner` | `Action<string>` | 内容模组在 `OnDisable` 时传入自己的 ID，撤销该模组注册的反应 |

所有模组的 `OnEnable` 执行完毕后，本框架从游戏液体列表建立位号表。此后 `RegisterLiquid` 返回 `false`。

## 与 ChemExt 一起使用

同时启用工坊 ChemExt 1.0.0 时，它先执行自己的完整注册表，随后本模组按优先级执行通过本接口注册的扩展反应。原版反应只执行一遍。两边的优先级分别排序，因此需要插在两个原版反应之间的配方，应只启用一个框架，或将配方注册到 ChemExt。请为每个配方选择一个注册入口。

## 开发环境

需要 .NET SDK 和 .NET Framework 4.7.2

1.
   ```powershell
   dotnet new install Alphard.ProbablyStolen.Templates
   dotnet new templatemod -n <工程名> --mod-id <模组ID>
   ``` 
2. 打开生成的 GameDir.txt，填写包含 Probably Stolen.exe 的游戏安装目录。保存后，用 Rider 打开<工程名>.sln。 
3. 自行修改 manifest.xml 中内容
4. 在 Rider 右上角选择 Build Run，点击运行, 初次启动需要在游戏内启用Mod并重启游戏。
5. 如果依赖项加载错误，右键项目选择重新加载所有项目
