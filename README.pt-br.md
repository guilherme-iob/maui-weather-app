# WeatherApp

[English](README.md) | **Português (Brasil)**

[![Continuous Integration](https://github.com/guilherme-iob/maui-weather-app/actions/workflows/ci-cd.yml/badge.svg)](https://github.com/guilherme-iob/maui-weather-app/actions/workflows/ci-cd.yml)
![C#](https://img.shields.io/badge/C%23-512BD4)
![.NET 11](https://img.shields.io/badge/.NET-11.0-512BD4)
![.NET MAUI](https://img.shields.io/badge/.NET-MAUI-512BD4)
![xUnit](https://img.shields.io/badge/Tests-xUnit-25A162)

## Visão geral

O WeatherApp é um aplicativo multiplataforma desenvolvido em C# e .NET MAUI para consultar as condições meteorológicas atuais de múltiplas cidades. Integra a API do OpenWeather para obtenção de dados meteorológicos e a Open-Meteo Geocoding API para busca de cidades e preenchimento automático.

O projeto utiliza o padrão Model-View-ViewModel (MVVM), separa o aplicativo MAUI da lógica central e inclui testes unitários automatizados e um pipeline de integração contínua.

## Funcionalidades

- Busca de cidades com sugestões de preenchimento automático (autocomplete).
- Identificação de cidades pelo nome, região e país.
- Adição e remoção de cidades da lista de clima.
- Exibição das condições meteorológicas atuais, temperatura em graus Celsius e ícones de clima.
- Exibição do horário local de cada cidade.
- Interface em português brasileiro.

## Capturas de tela

<p align="center">
  <img src="screenshots/screenshot1.png" alt="Lista de cidades e clima" width="220" height="450" />
  <img src="screenshots/screenshot2.png" alt="Busca de cidades e autocomplete" width="220" height="450"/>
  <img src="screenshots/screenshot3.png" alt="Tela de abertura do aplicativo" width="220" height="450"/>
</p>

## Tecnologias

| Tecnologia | Finalidade |
| --- | --- |
| C# / .NET 11 | Desenvolvimento da aplicação |
| .NET MAUI / XAML | Interface multiplataforma |
| MVVM | Arquitetura de apresentação |
| OpenWeather API | Dados meteorológicos atuais |
| Open-Meteo Geocoding API | Busca de cidades e geocodificação |
| xUnit | Testes unitários automatizados |
| GitHub Actions | Integração contínua |

## Estrutura do projeto

```text
maui-weather-app/
├── .github/
│   └── workflows/
│       └── ci-cd.yml
├── screenshots/
├── src/
│   ├── WeatherApp/
│   └── WeatherApp.Core/
├── tests/
│   └── WeatherApp.Tests/
├── .gitignore
├── global.json
└── WeatherApp.sln
```

- **WeatherApp:** Aplicativo MAUI contendo views, view models, recursos, código específico das plataformas e configurações da aplicação.
- **WeatherApp.Core:** Biblioteca compartilhada contendo models, DTOs, interfaces, helpers e services.
- **WeatherApp.Tests:** Projeto xUnit contendo testes automatizados de helpers e services.

O projeto MAUI referencia a biblioteca Core, mantendo a lógica compartilhada separada da interface gráfica.

## Como executar

### Pré-requisitos

- SDK do .NET 11 (versão 11.0.101, utilizada no CI).
- Workload do .NET MAUI para Android.
- Android SDK e JDK 21.
- Emulador ou dispositivo físico Android.
- Chave de API do OpenWeather.

O projeto possui Android, iOS, Mac Catalyst e Windows como plataformas-alvo. O Android é a plataforma atualmente validada pelo workflow de CI e requer API de nível 24 ou superior (Android 7.0 ou superior).

### 1. Clonar o repositório

```bash
git clone https://github.com/guilherme-iob/maui-weather-app.git
cd maui-weather-app
```

Instale o workload do Android, caso necessário:

```bash
dotnet workload install maui-android
```

### 2. Configurar a chave da API

Obtenha uma chave de API do OpenWeather e crie o seguinte arquivo:

```text
src/WeatherApp/Resources/Raw/secrets.json
```

Insira sua chave utilizando o formato abaixo:

```json
{
  "OpenWeatherApiKey": "SUA_CHAVE_DE_API"
}
```

Esse arquivo é ignorado pelo Git. Não versione sua chave de API. Uma chave incluída em um aplicativo móvel compilado não deve ser considerada um segredo confidencial de servidor.

### 3. Executar o aplicativo

Abra a solução `WeatherApp.sln` no Visual Studio com as ferramentas de desenvolvimento do .NET MAUI instaladas. Selecione a plataforma Android do projeto WeatherApp, escolha um emulador ou dispositivo conectado e execute o aplicativo.

Alternativamente, para compilar o projeto Android pela linha de comando com as dependências do Android configuradas:

```bash
dotnet build src/WeatherApp/WeatherApp.csproj -f net11.0-android -c Release -p:BuildAndroidOnly=true
```

## Executando os testes

Execute os testes unitários a partir da raiz do repositório:

```bash
dotnet test tests/WeatherApp.Tests/WeatherApp.Tests.csproj --configuration Release
```

## Integração contínua

O [workflow do GitHub Actions](.github/workflows/ci-cd.yml) é executado em pushes para a branch `master`, pull requests direcionados à `master` e acionamentos manuais.

1. **Testes unitários (Ubuntu):** Restaura as dependências e executa os testes unitários em configuração Release.
2. **Build Android (Windows):** Executado somente após a aprovação dos testes. Configura o .NET 11 e o JDK 21, instala o workload do MAUI para Android e as dependências do Android, e compila o aplicativo em configuração Release.
3. **Upload do artefato:** Disponibiliza o APK gerado como `WeatherApp-Android-CI` por 7 dias nos artefatos da execução do workflow.

O workflow valida a compilação e os testes sem exigir uma chave de API do OpenWeather. O APK é um artefato de CI, não uma versão de produção configurada com uma chave privada de assinatura.
