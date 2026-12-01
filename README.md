# dotnet Lab

## Authentication Server (keycloak) prepare

- docker run
    ```bash
    docker run -d -p 8080:8080 -p 8443:8443 \
        -e KEYCLOAK_ADMIN=user \
        -e KEYCLOAK_ADMIN_PASSWORD=password \
        quay.io/keycloak/keycloak start-dev
    ```
- import test client
    - client id testing json : [link](./keycloak/test_client.json)
    - open clients page</br>
        ![keycloak-clients-page.png](./img/keycloak-clients-page.png)
    - click import client</br>
        ![keycloak-clients-import-button.png](./img/keycloak-clients-import-button.png)
- set client scopes mappers
  - audience mapper</br>
    ![keycloak-client-scopes-mapper-audience.png](./img/keycloak-client-scopes-mapper-audience.png)
  - user name</br>
    ![keycloak-client-scopes-mapper-username.png](./img/keycloak-client-scopes-mapper-username.png)

### keycloak export

**這邊的 keycloak 都是使用 dev mode 啟動，所以使用的是 H2 資料庫**

**匯出命令最後沒有加上 `--users <mode>` 參數的目的是要使用預設的 `different_files` 方式匯出，其他還有以下模式**
- --users realm_file：把使用者寫進同一個 realm 檔（單一 JSON），所以看起來「合併在一起」。
- --users same_file：realm 一個檔、所有使用者集中在另一個單獨檔（兩個檔）。
- --users different_files（預設）：realm 一個檔、使用者分割成多個檔（*-users-0.json, *-users-1.json…），可用 --users-per-file 控制每檔人數。
- --users skip：不匯出使用者。

**這邊偷懶所有設定都直接在 master，因此是匯出 master，如果真的要實際在自己的服務中使用，建議重新審視設定**

#### 方法 1

- 建立當下容器的快照
```shell
docker commit keycloak kc-snap:export
#             <要快照的容器> <快照後的映象名稱>
```
- 使用快照執行備份指令
```shell
docker run --rm --name kc-export -v ${PWD}\keycloak\backup:/tmp/backup kc-snap:export export --dir /tmp/backup --realm master
```

#### 方法 2

- 要備份的 keycloak 容器需要將 `/opt/keycloak/data` 路徑掛到 volumes 上
- 使用另外一個 keycloak 容器連到同一個 volumes 並執行備份命令
```shell
docker run --rm --name kc-export --volumes-from keycloak -v ./keycloak/backup:/tmp/backup quay.io/keycloak/keycloak:26.3 export --dir /tmp/backup --realm master
```

#### ref

- https://stackoverflow.com/questions/72128765/import-realm-in-keycloak18-x
- https://www.keycloak.org/server/containers

## architecture ref

- https://romanglushach.medium.com/hexagonal-architecture-the-secret-to-scalable-and-maintainable-code-for-modern-software-d345fdb47347
- https://en.wikipedia.org/wiki/Hexagonal_architecture_(software)
- https://medium.com/idealo-tech-blog/hexagonal-ports-adapters-architecture-e3617bcf00a0

## ArchPrecept 套件與測試

ArchPrecept 從 NuGet.org 還原，版本集中在 [src/Directory.Build.props](src/Directory.Build.props)。Domain 的聚合、子實體、值物件與領域事件使用 `ArchPrecept.Contracts.Domain`。Application 透過 `ArchPrecept.Contracts.Application` 的 `IDomainEventDispatcher` 分派已儲存的文件更新事件，Infrastructure 使用目前宿主的 Wolverine 本機路由遞送事件。

產品專案在編譯時載入同版的 `ArchPrecept.Analyzers.Core`，共用 `core`、`ddd`、`web-api`、`messaging`、`framework`、`adapters` 與 `delivery` 七個 profile。Domain 與 Repository 依契約辨識，Wolverine handler、command 與 query 依 Application 命名空間和型別後綴辨識。[共用設定](src/archprecept.repository.xml)

各產品專案會收到一筆 `APDDD0002` 組件摘要。`archprecept.project.xml` 的 `layer` 標示架構層，`Expected` 用來追蹤代表型別與規則的適用狀態。例如，gRPC 專案宣告 `layer="delivery"` 並追蹤 `GreeterService`。Observability 是跨層元件，僅載入共用設定，組件摘要為 `no-recognized-roles`。要在命令列建置中查看摘要與型別明細，可在適用於所有受檢專案的 `.globalconfig` 將 `dotnet_diagnostic.APDDD0002.severity` 設為 `warning`。

| 能力 | 本專案的採用方式 |
| --- | --- |
| Domain 契約與值物件檢查 | 文件使用 `AggregateRoot<int>`，以既有序號載入與保存。gRPC 透過 `IGetSimpleDocumentUseCase` 取得文件。訂單快照以不可變集合保存明細，供 `APDDD1018`、`APDDD1019` 檢查。 |
| Application 儲存庫契約 | 訂單、貨運及文件採用 `IAggregateRepository` 的 `FindByIdAsync`／`SaveAsync`。文件用例在新增後回傳序號，更新成功才分派事件。文件、商品與庫存的查詢 port 採用 `IQueryRepository`，回傳查詢 DTO。 |
| 程序內訊息 | Wolverine 透過 `IDomainEventDispatcher` 分派已儲存的事件。`APDDD1011` 檢查同一 handler 是否混合 command 與 query。 |
| 外圍專案檢查 | `APDDD1020`、`APDDD1021` 檢查輸出轉接器的公開成員是否暴露持久化型別，以及公開具體類別是否密封。`APDDD1022` 至 `APDDD1024` 檢查 gRPC 入口的持久化存取、物件建立與建構式相依。 |
| 架構測試範本 | 使用 `ap-boundary-test` 檢查 Domain → Application 及 Application → SampleDb 兩條禁止的直接組件相依。 |

HTTP controller 直接注入 Use Case 介面。七個 Wolverine command／query handler 將訊息轉成相同 Use Case 的輸入，並傳遞取消權杖。`APDDD1014` 至 `APDDD1017` 在建置時檢查這些邊界、用例契約與相依性。此專案以目前狀態保存聚合，且事件在同一程序處理。事件歷史重播、跨程序訊息與投遞中繼資料目前沒有對應流程。`PageResult<T>` 適用於分頁查詢，此處的查詢按識別碼取得單筆資料。HTTP 回應沿用含追蹤識別碼與 API 版本的 `ApiResponse<T>`。

新事件會保留 `EventId` 與 UTC `OccurredOn`。讀取缺少這些欄位的舊文件事件時，會在當次反序列化補值。若使用 `EventId` 去重，需保存補值後的資料，才能讓同一筆舊訊息重讀時沿用相同 ID。

```powershell
dotnet restore dotnet-lab.slnx
dotnet build dotnet-lab.slnx -c Release --no-restore
dotnet test dotnet-lab.slnx -c Release --no-build
```

測試專案以 `PackageDownload` 固定 `ArchPrecept.Templates` 版本。既有的 [Application → SampleDb 邊界測試](src/dotnetLab.Tests/Architecture/ApplicationMustNotReferenceSampleDb.cs) 檢查編譯後的直接組件參考。日常測試可直接執行。若要用同一版範本新增其他測試，還原後執行以下命令，把已下載的 `.nupkg` 安裝到目前使用者的 .NET SDK。

```powershell
dotnet msbuild src/dotnetLab.Tests/dotnetLab.Tests.csproj -t:InstallArchPreceptTemplates
```

## 專案結構

> [warning]
> 以下內容為 AI 產生的草稿，編修中

本解決方案依 Clean Architecture / Hexagonal (Ports & Adapters) 原則規劃，將商業邏輯與外部世界嚴格分離；並以數字前綴標示層次，方便在 IDE 內快速辨識依賴方向（只能向「數字較小」的層級引用）。

### 整體架構

#### 方案資料夾規劃

dotnetLab Solution
├── 0. Shared-Kernel            // 共用核心與跨層關注點
├── 1. Core                      // 領域核心層
├── 2. Application               // 應用服務層
├── 3. Infrastructure and Persistence  // 基礎設施與持久層
├── 3. Presentation              // 表現層/外部介面
├── 5. Tooling                   // 開發工具
└── 6. Tests                     // 測試專案

#### 各方案資料夾中的專案倚賴方向

```
         ┌───────────────────────────┐
         │ 0. Shared-Kernel          │←─ 所有專案可使用的基礎類型/常數
         └───────────┬───────────────┘
                     │
         ┌───────────▼───────────────┐
         │ 1. Core (Domain)          │←─ 實體、值物件、聚合根、領域服務
         └───────────┬───────────────┘
                     │
         ┌───────────▼───────────────┐
         │ 2. Application            │←─ 用例(Use Case) / 服務介面(Port)
         └───────────┬───────────────┘
                     │
┌───────────┬────────▼────────┬──────────┐
│3. Infra & │ 3. Presentation │5. Tooling│
│Persistence│ (WebApi / gRPC) │          │
└───────────┴─────────────────┴──────────┘
                     │
               6. Tests（橫跨所有層）
```

### 各層詳細說明

| 資料夾 / 專案                                                                            | 角色                 | 內容重點                                                              | 只能依賴                                     |
|-------------------------------------------------------------------------------------|--------------------|-------------------------------------------------------------------|------------------------------------------|
| **共用領域契約**<br/>`ArchPrecept.Contracts.Domain` | NuGet 套件 | 提供 Entity、Aggregate Root、Value Object 與 Domain Event 契約 | — |
| **1. Core**<br/>`dotnetLab.Domain` | 域模型 | 實體、值物件、聚合根與領域事件 | ArchPrecept.Contracts.Domain |
| **2. Application**<br/>`dotnetLab.Application` | 應用服務 | 命令與查詢 Handler、DTO、Repository port | Domain、ArchPrecept.Contracts.Application、Observability |
| **3. Infrastructure and Persistence**<br/>`dotnetLab.Persistence.*`                 | Adapter (Outbound) | Repository 實作、EF Core/RDB 設定、第三方 API Gateway Client…              | Application (僅透過介面), Core, Shared-Kernel |
| **3. Presentation**<br/>`dotnetLab.WebApi`<br/>`dotnetLab.GrpcService`              | Adapter (Inbound)  | HTTP / gRPC 端點、Request ↔ DTO 映射、驗證、快取策略等，再透過 DI 呼叫 Application    | Application, Core, Shared-Kernel         |
| **5. Tooling**<br/>`dotnetLab.Analyzers`<br/>`dotnetLab.CrossCutting.Observability` | 開發工具               | Roslyn 檢查器、日誌/追蹤封裝 (OpenTelemetry)、建置 script…                     | 最小化依賴；避免引用 Presentation                  |
| **6. Tests**                                                                        | 測試                 | Unit / Integration / Contract 測試，使用 Testcontainers、xUnit          | 可引用任何被測專案                                |

#### 0. Shared-Kernel（共用核心）

核心共用元件，可被所有層參考，包含：

- `ArchPrecept.Contracts.Domain` 提供實體、聚合、值物件與領域事件的共用契約。
- ：監控、日誌記錄等跨切面關注點 **dotnetLab.CrossCutting.Observability**

#### 1. Core（領域核心層）

領域模型及業務規則的核心，獨立於任何技術框架：

- ：包含領域實體、值物件、領域事件、領域服務等 **dotnetLab.Domain**

#### 2. Application（應用服務層）

協調領域物件並執行業務用例：

- ：包含業務流程、應用服務、命令/查詢處理等 **dotnetLab.Application**

#### 3. Infrastructure and Persistence（基礎設施與持久層）

提供技術實作，支持其他層的功能需求：

- ：資料庫結構定義與映射 **dotnetLab.Persistence.Metadata.SampleDb**
- ：資料庫存取實作（EF Core/Dapper） **dotnetLab.Persistence.Repositories**

#### 3. Presentation（表現層）

處理外部請求並轉換為內部命令：

- ：REST API 端點 **dotnetLab.WebApi**
- ：gRPC 服務端點 **dotnetLab.GrpcService**

#### 5. Tooling（開發工具）

開發輔助工具與分析器：

- [dotnetLab.Analyzers](src/dotnetLab.Analyzers/README.md) 示範如何為 Web API 請求模型撰寫專案專用的命名規則。

#### 6. Tests（測試專案）

各層級的測試專案（單元測試、整合測試、端對端測試等）

### 依賴方向原則

本專案嚴格遵循 Clean Architecture 的依賴方向：依賴只能從外層指向內層，內層不依賴外層。具體來說：

1. **Domain** 層使用 `ArchPrecept.Contracts.Domain`，相依項目不包含外層專案。
2. **Application** 層依賴 Domain，但不依賴基礎設施或表現層
3. **Infrastructure** 實作 Domain 層定義的介面，透過依賴反轉原則與內層溝通
4. **Presentation** 層依賴 Application 層，處理 HTTP 請求、回應等

這種依賴方向確保了：

- 業務規則不受技術實作影響
- 內層可獨立測試，不依賴外部資源
- 外部技術組件可輕易替換，不影響核心業務邏輯

### 技術實現

- **資料持久化**：採用 Entity Framework Core 與 Dapper 混合方式
- **API 介面**：同時支援 REST API 與 gRPC 服務
- **程式碼品質**：使用 ArchPrecept Roslyn 分析器檢查領域與架構規範
- **監控與可觀測性**：整合日誌、指標與追蹤功能

本架構設計旨在確保系統的可維護性、可測試性與可擴展性，使團隊能夠專注於領域邏輯，同時便於技術演進。
