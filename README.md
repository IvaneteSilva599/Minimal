## 💼 Minimal.API

Uma API minimalista desenvolvida com ASP.NET Core, criada para praticar a construção de endpoints de forma simples e objetiva.

O projeto tem como foco entender a estrutura das Minimal APIs e como criar rotas, realizar operações básicas e testar funcionalidades no Swagger.

> ℹ️ Este projeto foi desenvolvido com orientação do tutor **Daniel** da DIO, como parte de um exercício prático de aprendizado.


---


## 🎯 Objetivos

Aplicar conceitos como:

CRUD com Minimal API

Organização em camadas (DTOs, Services, Repositories)

Persistência com Entity Framework Core

Documentação com Swagger


---


## 🚀 Como executar

1️⃣ Acesse a pasta do projeto

cd Minimal

2️⃣ Restaure os pacotes

dotnet restore

3️⃣ Atualize o banco de dados

dotnet ef database update

4️⃣ Navegue até o diretório principal

cd Minimal.API

5️⃣ Rode a aplicação

dotnet run


---


## 🔐 Autenticação com JWT

A autenticação da aplicação é baseada em JWT (JSON Web Token) e é destinada exclusivamente a usuários administradores.

Apenas o Administrador pode realizar login e gerar o token de acesso, utilizando o endpoint de autenticação.

O token JWT é utilizado para autorizar chamadas a endpoints protegidos.


---


## 📁 Estrutura do Projeto

📦 **Minimal.API**  
├── 📂 **Domain**  
│   ├── 📂 DTOs — Objetos de transferência de dados entre camadas  
│   ├── 📂 Entities — Entidades principais do domínio  
│   ├── 📂 Enums — Tipos enumerados usados para representar constantes  
│   ├── 📂 ModelViews — Modelos utilizados para exibição ou resposta  
│   └── 📂 Services — Regras de negócio e lógica de domínio  
│  
├── 📂 **Infrastructure**  
│   └── 📂 Db — Configurações e contexto de acesso ao banco de dados  
│  
├── 📂 **Tests**  
│   ├── 📂 Mocks — Simulações de objetos e dependências para testes  
│   ├── 📂 Requests — Requisições de teste para endpoints da API  
│   └── 📂 Services — Testes de serviços e lógica de negócio  
│  
├── 📂 **Helpers** — Funções utilitárias e auxiliares  
│  
├── 📜 **Program.cs** — Ponto de entrada da aplicação  
├── 📜 **Startup.cs** — Configuração de serviços e pipeline da aplicação  
└── 📜 **README.md** — Documentação do projeto


---


## 🧰 Tecnologias Utilizadas

Ferramentas e frameworks aplicados no projeto:

C# / .NET 9

Entity Framework Core 9.0

SQL Server Express

Swagger (Swashbuckle)

MSTest


---

📄 .gitignore

Arquivos ignorados pelo Git para evitar que sejam versionados:

bin/

obj/

*.user

*.suo

.vs/

.vscode/

.env


---


 🗂 Repositórios

Histórico de versões do projeto:

GitHub Antigo — [IvaneteDebug](https://github.com/IvaneteDebug)

GitHub Atual — [IvaneteSilva599](https://github.com/IvaneteSilva599)

---

 📝 Extras

Funcionalidades adicionais implementadas:

✅ Documentação Swagger disponível em /swagger

🔐 Autenticação JWT com controle de acesso por perfil

🧩 Validação de dados com retorno estruturado

🧪 Testes automatizados com MSTest e mocks

📌 Controle de versão via Git & GitHub

---

 👩‍💻 Autora

Feito com ❤ por Ivanete Silva

 🔗 [LinkedIn](https://www.linkedin.com/in/ivanete-silva)
