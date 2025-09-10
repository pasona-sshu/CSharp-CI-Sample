# CSharp CI Sample

GitHub Actions と xUnit を用いた .NET (C#) プロジェクトのシンプルな CI サンプルです。

## 構成
```
CSharp-CI-Sample.sln
SampleConsoleApp/         # 本番アプリコード
SampleLibrary/            # 本番ライブラリコード (Calculator など)
SampleLibrary.Tests/      # xUnit テスト
.github/workflows/ci.yml  # CI ワークフロー定義
```

## 使い方
### ローカル実行
```powershell
# 依存関係復元
.dotnet restore
# ビルド
.dotnet build -c Release
# テスト (+ カバレッジ)
.dotnet test -c Release --collect:"XPlat Code Coverage"
```

### GitHub Actions
`main` ブランチへの push / PR 作成で以下を自動実行します。
- `dotnet restore`
- `dotnet build`
- `dotnet test` (TRX とカバレッジ収集)
- 成果物 (TestResults) をアーティファクトとして保存

## カバレッジレポート拡張 (任意)
coverlet.collector により `TestResults` 配下にカバレッジファイル (cobertura など) が生成されます。より詳細な HTML レポートが必要な場合は `reportgenerator` を追加し、ワークフローで生成+アップロードしてください。

## 今後の拡張例
- 静的解析 (`dotnet format`, `sonarscanner`) の追加
- マトリクスビルド (OS / .NET 複数バージョン)
- PR コメントにカバレッジ要約を投稿
- NuGet パッケージ公開 (タグ作成時) ワークフロー

