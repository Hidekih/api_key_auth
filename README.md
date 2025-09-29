# Sobre

Api com autenticação via ApiKeys e sistema de criação e gerenciamento das ApiKeys.

## Techs

Api em C# (.Net 8) com minimal API, FastEndpoints e EfCore.

## Execute você mesmo

Antes de mais nada, para executar a aplicação você precisa ter intalado a SKD do .Net 8. 
https://dotnet.microsoft.com/pt-br/download/visual-studio-sdks

Ao clonar o repositório, entre na pasta `Source` e faça o restore dos pacotes:
```md
cd Source && dotnet restore
```

Agora crie o arquivo `appsettings.json` dentro da pasta `Source` (siga o exemplo do arquivo `Source/appsettings.example.json`).

### Como subir o banco

Com o arquivo `appsettings.json` configurado, execute as migrations para criar o banco de dados. (Utilize o SQL Server).

```md
dotnef ef database update
```

Com o banco criado agora basta executar a aplicação, o swagger será aberto e você conseguir ver e executar todos os endpoints.
```md
doenet run
```

## Referências

https://cloud.google.com/docs/authentication/api-keys-best-practices?hl=pt-br
https://balta.io/blog/aspnet-autenticacao-apikey?utm_source=chatgpt.com
https://www.freecodecamp.org/news/best-practices-for-building-api-keys-97c26eabfea9
https://code-maze.com/aspnetcore-api-key-authentication/?utm_source=chatgpt.com
https://www.camiloterevinto.com/post/simple-and-secure-api-keys-using-asp-net-core?utm_source=chatgpt.com
https://medium.com/@kittikawin_ball/securing-asp-net-core-apis-with-api-keys-and-hmac-508665dc5e3d
