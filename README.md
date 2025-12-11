# Gerador de Senhas Fortes em C#

Um utilitário de linha de comando (CLI) desenvolvido em C# para gerar senhas fortes e personalizáveis. O projeto demonstra o uso de lógica de aleatoriedade, manipulação de strings e a integração com bibliotecas de terceiros via NuGet.

## 🚀 Funcionalidades

* **Tamanho Personalizável**: O usuário pode definir o comprimento desejado para a senha (com um mínimo de 8 caracteres).
* **Conjunto de Caracteres Configurável**: Permite escolher se a senha deve incluir:
    * Letras Maiúsculas
    * Números
    * Símbolos
* **Geração Robusta**: O algoritmo garante que a senha final contenha pelo menos um caractere de cada conjunto escolhido, além de embaralhar o resultado final para máxima aleatoriedade.
* **Copiar para Área de Transferência**: Oferece a opção de copiar a senha gerada diretamente para a área de transferência, de forma multiplataforma.

## 🛠️ Tecnologias Utilizadas

* **C# / .NET**: Plataforma de desenvolvimento.
* **TextCopy**: Uma biblioteca leve do NuGet para fornecer acesso à área de transferência de forma multiplataforma (Windows, macOS, Linux).

## ⚙️ Como Executar

Você precisará ter o [.NET SDK](https://dotnet.microsoft.com/download) instalado em sua máquina.

1.  **Clone o repositório:**
    ```bash
    git clone [https://github.com/seu-usuario/seu-repositorio.git](https://github.com/seu-usuario/seu-repositorio.git)
    ```
2.  **Navegue até o diretório do projeto:**
    ```bash
    cd seu-repositorio
    ```
3.  **Instale as dependências:**
    Este projeto utiliza a biblioteca `TextCopy`. Execute o comando abaixo para adicioná-la ao projeto:
    ```bash
    dotnet add package TextCopy
    ```
4.  **Execute o programa:**
    Use o comando `dotnet run` para compilar e iniciar a aplicação no seu terminal.
    ```bash
    dotnet run
    ```

## 🎮 Exemplo de Uso

```
=====================================
     Gerador de Senhas Fortes C#
=====================================
Autor: Ricardo Fiorini Cuato

Digite o tamanho da senha (mínimo 8): 16
Incluir letras maiúsculas? (S/N): s
Incluir números? (S/N): s
Incluir símbolos? (S/N): s

-------------------------------------
Sua senha gerada é: 8}pYq!Rk#G2wE(a5
-------------------------------------

Deseja copiar a senha para a área de transferência? (S/N): s
Senha copiada com sucesso!

Deseja gerar outra senha? (S/N): n

Obrigado por usar o gerador de senhas!
```

---
**Desenvolvido por Ricardo Fiorini Cuato**