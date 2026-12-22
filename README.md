# Terentus – Discord Bot Template

[English](#english) | [Português](#português)

## English

Terentus is an open-source template developed in C# with .NET 10, designed to serve as a generic, modular, and reusable foundation for Discord bot development.

The project uses abstract classes and shared components to simplify the implementation of Slash and Prefix commands, allowing the same logic to be reused across different execution methods.

Its architecture aims to facilitate maintenance, code organization, and feature expansion, eliminating the need to rebuild the core infrastructure for every new project.

The main settings are centralized in the `appsettings.json` file, while credentials and sensitive information are managed through environment variables.

### Key Features

- Developed in C# with .NET 10.
- Integration with Discord.Net.
- Support for Slash Commands and Prefix Commands.
- Automatic command module discovery and registration.
- Modular and extensible architecture.
- Data persistence with Entity Framework Core and SQL Server.
- Centralized logging and exception handling.
- Simplified configuration and credential management through environment variables.

### Objective

To provide a reusable infrastructure that allows developers to focus on implementing specific features without having to rebuild the fundamental structure of a Discord bot.

---

## Português

Terentus é um template open-source desenvolvido em C# com .NET 10, projetado para servir como uma base genérica, modular e reutilizável para o desenvolvimento de bots para Discord.

O projeto utiliza classes abstratas e componentes compartilhados para simplificar a implementação de comandos Slash e Prefix, permitindo reutilizar a mesma lógica entre diferentes formas de execução.

Sua arquitetura busca facilitar a manutenção, a organização do código e a expansão de funcionalidades, eliminando a necessidade de reconstruir a infraestrutura básica a cada novo projeto.

As principais configurações são centralizadas no arquivo `appsettings.json`, enquanto credenciais e informações sensíveis são gerenciadas por variáveis de ambiente.

### Principais características

- Desenvolvido em C# com .NET 10.
- Integração com Discord.Net.
- Suporte a Slash Commands e Prefix Commands.
- Descoberta e registro automático de módulos de comandos.
- Arquitetura modular e extensível.
- Persistência de dados com Entity Framework Core e SQL Server.
- Sistema centralizado de logging e tratamento de exceções.
- Configuração simplificada e gerenciamento de credenciais por variáveis de ambiente.

### Objetivo

Fornecer uma infraestrutura reutilizável para que desenvolvedores possam concentrar seus esforços na implementação de funcionalidades específicas, sem precisar reconstruir a estrutura fundamental de um bot para Discord.