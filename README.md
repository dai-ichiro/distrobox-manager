# distrobox manager

distrobox のコンテナーを起動・停止するためのアプリケーションです。

## 概要

指定した distrobox コンテナー（例: llama-sycl`）を起動し、コンテナー内のスクリプトを実行、停止するための GUI ツールです。内部では次の 2 つのコマンドを実行します。

```
distrobox enter llama-sycl -- sh /home/hoge/distrobox/llama-sycl/serve.sh 
distrobox llama-sycl -Y
```

## 動作環境

- **OS**: Ubuntu 26.04
- **フレームワーク**: .NET 10.0

## 設定ファイル (`settings.json`)

実行ファイル (`MyGuiApp`) と同じフォルダに `settings.json` を配置して動作を設定します。

```json
{
  "ContainerName": "llama-sycl",
  "Command": "sh /home/hoge/distrobox/llama-sycl/serve.sh"
}
```

### 設定項目

- **`ContainerName`**: 操作対象のコンテナー名（例: `llama-sycl`）
- **`Command`**: 起動時にコンテナーで実行するコマンド（例: `sh /home/hoge/distrobox/llama-sycl/serve.sh`）

両方とも必須です。未設定または形式が不正な場合は、起動時にエラーダイアログが表示されます。

## 使用方法

1. `settings.json` にコンテナー名とスクリプトパスを指定します。
2. アプリケーションを実行します。
3. **「Start」** ボタンをクリックするとコンテナーが起動し、指定スクリプトが実行されます。
4. **「Stop」** ボタンをクリックするとコンテナーが停止します。

## Building

### Run

```bash
dotnet run
```

### Build

```bash
dotnet build
```

#### Release Build (Publish)

```bash
dotnet publish -c Release \
-r linux-x64 \
--self-contained true \
-p:PublishSingleFile=true \
-p:PublishReadyToRun=true \
-o ./publish
```
