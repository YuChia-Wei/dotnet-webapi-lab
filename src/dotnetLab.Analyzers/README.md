# dotnetLab.Analyzers

此專案示範如何撰寫與封裝這個 repo 專用的 Roslyn 規則。新增規則前，請先比對目前固定版本的 ArchPrecept 套件內的 `rules/catalog.xml` 與對應規則的觸發條件。

`LAB001` 會檢查 `dotnetLab.WebApi.Controllers.Requests` 命名空間中的公開頂層類別與結構。若型別名稱缺少 `Request` 後綴，例如 `CreateShipment`，就會產生警告。改名為 `CreateShipmentRequest` 即符合專案的 Web API 命名規範。

建置方案會產生示範用 NuGet 套件。要試用 `LAB001`，可在 Web API 專案將此專案加入為 `OutputItemType="Analyzer"`、`ReferenceOutputAssembly="false"` 的 `ProjectReference`。

原有的 `DDD001` 與 `DDD002` 已移除。產品專案使用 ArchPrecept 的 `APDDD1018` 與 `APDDD1019` 檢查值物件。
