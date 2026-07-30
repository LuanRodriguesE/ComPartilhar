# Plano de Testes de Software

O Plano de Testes de Software define os propósitos, as abordagens e as etapas a serem seguidas durante o processo de verificação de um sistema. Seu principal objetivo é assegurar que o software atenda corretamente aos requisitos especificados e funcione de forma adequada. Por meio desse plano, torna-se possível detectar falhas, aprimorar a aplicação, elevar o nível de qualidade do produto final e contribuir para a redução de custos ao longo do desenvolvimento.

Seguem abaixo os casos de testes definidos para o referido projeto:
| **Caso de Teste** 	| **CT01 – Exibir Landing Page Inicial** 	|
|:---:	|:---:	|
|	Requisito Associado 	| RF-01 - Exibir a landing page inicial do sistema com informações sobre a plataforma, destacando botões de acesso para doadores e receptores, além de seções explicando como funciona o processo de doação. |
| Objetivo do Teste 	| Verificar exibição da landing page com informações e botões. |
| Passos 	|  1. Acessar URL principal; <br> 2. Verificar botões de doador/receptor; <br> 3. Verificar seções explicativas. |
|Critério de Êxito | - Todos os elementos visuais são exibidos corretamente. |
|  	|  	|
| **Caso de Teste** 	| **CT02 – Cadastro e Login de Usuário (Doador/Receptor)**	|
|Requisito Associado | RF-02	- Permitir que doadores e receptores façam login no sistema e sejam direcionados ao painel correspondente ao seu perfil. O login deve oferecer cadastro, login e recuperação de senha. |
| Objetivo do Teste 	| Validar cadastro e login de usuários (doador e receptor). |
| Passos 	|  1. Clicar em 'Cadastrar'; <br> 2. Preencher dados; <br> 3. Efetuar login; <br> 3. Verificar painel correspondente. |
|Critério de Êxito | - Cadastro realizado, login funcional e painel correto exibido. |
|  	|  	|
| **Caso de Teste** 	| **CT03 – Envio de E-mail de Boas-vindas**	|
|Requisito Associado | RF-03	- Enviar notificações por e-mail aos usuários em dois casos: (1) e-mail de boas-vindas ao concluir o cadastro, e (2) e-mail de recuperação de senha quando solicitado. |
| Objetivo do Teste 	| Verificar envio de e-mail de boas-vindas após cadastro |
| Passos 	|  1. Cadastrar novo usuário; <br> 2. Verificar e-mail recebido. |
|Critério de Êxito | - E-mail de boas-vindas é recebido com conteúdo correto. |
|  	|  	|
| **Caso de Teste** 	| **CT04 – Cadastro de Nova Doação**	|
|Requisito Associado | RF-04	- Permitir que o doador cadastre/publique uma doação informando título, descrição, itens, data de vencimento, janela de retirada, quantidade e categoria. |
| Objetivo do Teste 	| Cadastrar nova doação com todos os campos obrigatórios |
| Passos 	|  1. Acessar painel doador; <br> 2. Clicar 'Nova Doação'; <br> 3. Preencher e salvar. |
|Critério de Êxito | - Doação salva com sucesso e status “Ativa” exibido. |
|  	|  	|
| **Caso de Teste** 	| **CT05 – Listagem de Doações por Status**	|
|Requisito Associado | RF-05	- Permitir que o doador visualize a lista de suas doações classificadas por status (Ativas, Reservadas, Retiradas, Canceladas, Expiradas). |
| Objetivo do Teste 	| Verificar listagem de doações por status |
| Passos 	|  1. Acessar painel doador; <br> 2. Verificar lista por status. |
|Critério de Êxito | - Lista exibida com doações corretamente agrupadas. |
|  	|  	|
| **Caso de Teste** 	| **CT06 – Exibição de Métricas do Doador**	|
|Requisito Associado | RF-06	- Permitir que o doador acesse um dashboard com métricas de suas doações (percentual doado, ranking de estabelecimentos e posição do seu estabelecimento). |
| Objetivo do Teste 	| Verificar exibição de métricas do painel doador |
| Passos 	|  1. Acessar painel; <br> 2. Verificar dados de ranking, percentual, etc. |
|Critério de Êxito | - Métricas visíveis e coerentes com dados reais. |
|  	|  	|
| **Caso de Teste** 	| **CT07 – Filtro e Visualização de Doações Disponíveis**	|
|Requisito Associado | RF-07	- Permitir que o receptor visualize todas as doações disponíveis na sua cidade e possa filtrar as doações por categoria (ex:. Alimentos, vestuário…) |
| Objetivo do Teste 	| Verificar visualização e filtro de doações disponíveis |
| Passos 	|  1. Acessar painel receptor; <br> 2. Aplicar filtro por categoria. |
|Critério de Êxito | - Resultados filtrados corretamente conforme categoria. |
|  	|  	|
| **Caso de Teste** 	| **CT08 – Agendamento de Retirada de Doação**	|
|Requisito Associado | RF-08	- Permitir que o receptor agende a retirada de uma doação no ponto de coleta da sua cidade gerando uma reserva de coleta. |
| Objetivo do Teste 	| Agendar retirada de uma doação |
| Passos 	|  1. Escolher doação; <br> 2. Selecionar "Solicitar Doação"; <br> 3. Confirmar reserva. |
|Critério de Êxito | - Reserva salva com sucesso e exibida no histórico. |
|  	|  	|
| **Caso de Teste** 	| **CT9 – Histórico de Retiradas (Próximas/Finalizadas)**	|
|Requisito Associado | RF-09	- Permitir que o receptor visualize o histórico de retiradas, classificadas em “Próximas retiradas” e “Retiradas finalizadas”. |
| Objetivo do Teste 	| Verificar histórico de retiradas (próximas/finalizadas) |
| Passos 	|  1. Acessar histórico no painel receptor; <br> 2. Visualizar listas. |
|Critério de Êxito | - Retiradas corretamente classificadas nas abas. |
|  	|  	|
| **Caso de Teste** 	| **CT10 – Edição de Perfil e Logout de Usuário**	|
|Requisito Associado | RF-10	- Permitir que o receptor e doador edite seus dados cadastrais e faça logout na plataforma. |
| Objetivo do Teste 	| Editar dados do doador e efetuar logout |
| Passos 	|  1. Acessar configurações; <br> 2. Editar e salvar; <br> 3. Efetuar logout. |
|Critério de Êxito | - Dados atualizados e logout redireciona corretamente. |
|  	|  	|
| **Caso de Teste** 	| **CT11 – Visualização do código de confirmação da doação**	|
|Requisito Associado | RF-11	- Permitir que o receptor gere o código de confirmação a ser informado no momento da retirada com o doador e assim finalizar o processo de doação. |
| Objetivo do Teste 	| Visualizar pontos de coleta com georreferenciamento |
| Passos 	|  1. Acessar a doação agendada; <br> 2. Clicar no botão "Gerar Código"; <br> 3. Verificar se é informado um código de 6 dígitos. |
|Critério de Êxito | - Pontos exibidos em mapa com distâncias aproximadas. |
|  	|  	|
| **Caso de Teste** 	| **CT12 – Bloqueio de Agendamento ao Atingir Limite**	|
|Requisito Associado | RF-12	- Bloquear novos agendamentos de retirada quando o usuário atingir o limite configurado (ex.: 3 reservas por semana). |
| Objetivo do Teste 	| Verificar bloqueio de agendamento ao atingir limite |
| Passos 	|  1. Agendar 3 retiradas; <br> 2. Tentar quarta reserva na mesma semana. |
|Critério de Êxito | - Sistema bloqueia nova reserva e exibe mensagem. |
|  	|  	|
| **Caso de Teste** 	| **CT13 – Expiração Automática de Doações**	|
|Requisito Associado | RF-13	- Alterar automaticamente o status de uma doação para “EXPIRADA” quando a data de vencimento for atingida. |
| Objetivo do Teste 	| Verificar expiração automática de doações |
| Passos 	|  1. Criar doação com vencimento próximo; <br> 2. Aguardar data; <br> 3. Verificar status. |
|Critério de Êxito | - Status alterado automaticamente para “Expirada”. |
|  	|  	|
| **Caso de Teste** 	| **CT14 – Visualização de Avaliações pelo Doador**	|
|Requisito Associado | RF-14	- Permitir que receptores visualizem e avaliem os doadores e que os doadores visualizem o histórico de avaliações do estabelecimento. |
| Objetivo do Teste 	| Visualizar histórico de avaliações recebidas (doador) |
| Passos 	|  1. Acessar painel; <br> 2. Ir para aba de avaliações. |
|Critério de Êxito | - Avaliações visíveis e organizadas corretamente. |
|  	|  	|
| **Caso de Teste** 	| **CT15 – Avaliação de Doador pelo Receptor**	|
|Requisito Associado | RF-14	- Permitir que receptores visualizem e avaliem os doadores e que os doadores visualizem o histórico de avaliações do estabelecimento. |
| Objetivo do Teste 	| Avaliar um doador após retirada concluída |
| Passos 	|  1. Acessar retirada; <br> 2. Clicar em 'Avaliar'; <br> 3. Preencher e enviar. |
|Critério de Êxito | - Avaliação salva com sucesso e vinculada ao doador. |
|  	|  	|
| **Caso de Teste** 	| **CT16 – Compatibilidade com navegadores**	|
|Requisito Associado | RNF-02 – A aplicação deve ser compatível com os principais navegadores (Chrome, Firefox e Edge). |
| Objetivo do Teste 	| Validar o funcionamento da aplicação nos navegadores suportados |
| Passos 	|  1. Acessar a aplicação no Chrome, Firefox e Edge; <br> 2. Realizar login como doador e receptor; <br> 3. Cadastrar uma doação e agendar uma retirada. |
|Critério de Êxito | - Todas as funcionalidades testadas funcionam sem erros nos três navegadores. |
|  	|  	|
| **Caso de Teste** 	| **CT17 – Banco de Dados SQL Server**	|
|Requisito Associado | RNF-03 – A aplicação deve utilizar o Microsoft SQL Server para armazenamento de dados. |
| Objetivo do Teste 	| Confirmar que o banco utilizado é o SQL Server e que os dados são corretamente persistidos. |
| Passos 	|  1. Acessar a aplicação e cadastrar uma nova doação; <br> 2. Abrir o banco no SQL Server Management Studio; <br> 3. Verificar se a doação foi registrada na tabela correspondente. |
|Critério de Êxito | - O registro aparece no SQL Server e a conexão da aplicação aponta para esse SGBD. |
|  	|  	|
| **Caso de Teste** 	| **CT18 – Responsividade em dispositivos móveis**	|
|Requisito Associado | RNF-04 – O sistema deve ser responsivo para rodar em dispositivos móveis. |
| Objetivo do Teste 	| Verificar a responsividade da aplicação em diferentes tamanhos de tela. |
| Passos 	|  1. Acessar a aplicação em um navegador desktop e redimensionar para telas de celular; <br> 2. Acessar via navegador em smartphone; <br> 3. Testar navegação em páginas de doador e receptor. |
|Critério de Êxito | - O layout se adapta corretamente e não há falhas de posicionamento ou sobreposição de elementos. |
|  	|  	|
| **Caso de Teste** 	| **CT19 – Login obrigatório para uso da aplicação**	|
|Requisito Associado | RNF-05 – Para que qualquer usuário utilize a aplicação é necessário que esteja logado. |
| Objetivo do Teste 	| Garantir que funções internas só podem ser acessadas após login. |
| Passos 	|  1. Acessar a URL da aplicação sem estar logado; <br> 2. Tentar acessar páginas restritas (doações, retiradas, painel de métricas). |
|Critério de Êxito | - Em todos os casos o sistema redireciona para a tela de login. |
|  	|  	|
| **Caso de Teste** 	| **CT20 – Autenticação obrigatória via HTTPS**	|
|Requisito Associado | RNF-06 – A autenticação deve ser realizada obrigatoriamente por HTTPS. |
| Objetivo do Teste 	| Garantir que o login só é permitido em conexão segura. |
| Passos 	|  1. Acessar a URL utilizando https:// e realizar login; <br> 2. Tentar acessar a aplicação via http:// e observar comportamento. |
|Critério de Êxito | - O login só é permitido em HTTPS; <br> - Em HTTP o sistema deve redirecionar para HTTPS ou bloquear o acesso. |
|  	|  	|
| **Caso de Teste** 	| **CT21 – Verificação da linguagem utilizada (C# e Entity Framework)**	|
|Requisito Associado | RNF-07 – A linguagem a ser utilizada deve ser C# com Entity Framework. |
| Objetivo do Teste 	| Confirmar que a aplicação foi desenvolvida em C# e usa Entity Framework para persistência. |
| Passos 	|  1. Acessar o código-fonte no Visual Studio; <br> 2. Verificar arquivos com extensão .cs; <br> 3. Analisar referências ao Entity Framework no projeto. |
|Critério de Êxito | - O código está implementado em C# e a persistência utiliza o Entity Framework. |
