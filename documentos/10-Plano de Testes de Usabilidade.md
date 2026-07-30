# Plano de Testes de Usabilidade

Os testes de usabilidade permitem avaliar a qualidade da interface com o usuário da aplicação interativa.
Essa interação possui dois tipos de usuários Doador e Receptor, e entre eles existe a comunicação por parte do Doador alimentos e roupas sendo oferecidas ao receptor.
O planejamento dos testes a serem executados com os usuários são descritos a seguir: objetivos, paticipantes, roteiro das tarefas a serem desempenhadas pelos usuários e análise.
Um plano de teste de usabilidade deverá conter:

## 1.Objetivos

Antes de iniciar os testes, é essencial definir o que se deseja avaliar na usabilidade do sistema.
Segue o objetivo do usuário do Doador:

- Facilitar o acesso por meio da navegação por categoria de estabelecimento de doação.
- Verificar se as telas estão de acesso fácil e intuitiva.
- Testar o estabelecimento e produtos cadastrados.
- Avaliar a eficiência e a satisfação do usuário ao concluir todo o processo até o recebimento da doação.
- Identificar problemas e alguma dificuldade ao usuário.

Segue o objetivo do usuário do Receptor:

- Verificar o estabelecimento cadastrado e os itens disponíveis para doação.
- Agendamento para retirada de doação local, data e horários.
- Identificar dificuldades e barreiras ao acesso de uso.
- Avaliar o espabelecimento doador após o recebimento.


## 2.Seleção dos participantes

Os participantes são os Doadores(Dono do Estabelecimento), e Receptores(Pessoas Necessitadas).
Haverá interaçãos entre os participantes onde o Receptor agendará data e horário, e fará a retirada com o Doador.
As características destes participantes são descritas a seguir:

- Pessoas entre 18 e 70 anos;
- Homens e mulheres;
- Possui conexão com internet estável;
- Possui algum eletrônico como computador, tablet ou celular;
- Possui número de telefone ou celular.
- Possui e-mail válido;

## 3.Critérios para selecionar participantes

- Perfis variados (experientes e iniciantes no sistema).
- Diferentes níveis de familiaridade com tecnologia.
- Pessoas necessitam de um computador ou celular com internet.
  
## 4.Definição de cenários de teste

Os cenários representam tarefas reais que os usuários executam no sistema. Neste projeto, cada grupo deverá definir, no mínimo, **CINCO cenários para a aplicação** e cada cenário deve incluir:

- Objetivo: O que será avaliado.
- Contexto: Itens disponíveis leva o usuário ao agendamento com o sistema.
- Tarefa: O agendamento que o usuário deve realizar.
- Critério de sucesso: Como determinar se a tarefa foi concluída corretamente.

**Exemplo: Cenário 1**

**Objetivo:** Avaliar a facilidade e eficiência do usuário em pesquisar, agendar, adicionar um produto ao carrinho e finalizar a retirada com o agendamento de data, horário e local sem dificuldades.

**Contexto:** O usuário deseja retirar a doação por um celular e notebook para uso pessoal. Para isso, ele deverá entrar no site www.compartilhar.com.br para buscar estabelecimento e doações disponíveis, alimento ou roupa, adicionar o item ao carrinho e finalizar o pedido com um código referente.

**Tarefa(s):**

- Acessar o site e selecione a categoria de estabelecimento de doação.
- Escolher um dos Estabelecimento e acessar a página de doação.
- Adicionar os itens alimento ou roupas ao carrinho.
- Finalizar o pedido, preencher os dados pessoais e fazendo agendamento por data, horário e local da sua retirada.
- Confirmar a transação e verificar a tela de agendamento concluído.

**Critério(s) de Sucesso(s):**

- O usuário consegue encontrar os item e alimento ou roupa sem dificuldades.
- O estabelecimento e itens são adicionado ao carrinho corretamente.
- Ao finalizar agendamento com sucesso, e o usuário visualiza a confirmação do pedido com um código.
- Todo o processo ocorre em menos de 5 minutos, sem necessidade de assistência.


| **Caso de Teste** 	| **CTU1 – Cadastrar perfil** 	|
|:---:	|:---:	|
|	Perfil 	| Cadastro de Doador e Receptor|
| Objetivo do Teste 	|Exibir a landing page inicial do sistema com informações sobre a plataforma, destacando botões de acesso para doadores e receptores, além de seções explicando como funciona o processo de doação|
| Passos 	| Acesse o link do site pelo browser de preferência do usuário, identifique e clique na opção "Cadastrar", preencha os campos presentes, clique em "Cadastrar" |

| Caso de Teste 	| CTU2 – Efetuar login	|
|:---:	|:---:	|
|Perfil | Login Doador e Receptor |
| Objetivo do Teste 	| Permitir que doadores e receptores façam login no sistema e sejam direcionados ao painel correspondente ao seu perfil. O login deve oferecer cadastro, login e recuperação de senha|
| Passos 	| Acesse o navegador, clique no botão "Entrar", preencha o campo de e-mail, preencha o campo da senha, clique em "Login" |

| Caso de Teste 	| CTU3 – Recuperação de Senha	|
|:---:	|:---:	|
|Perfil | Login Doador e Receptor | 
| Objetivo do Teste 	| Enviar notificações por e-mail aos usuários em dois casos: (1) e-mail de boas-vindas ao concluir o cadastro, e (2) e-mail de recuperação de senha quando solicitado|
| Passos 	| Acesse o navegador, clique no botão "Entrar", preencha o campo de e-mail, preencha o campo da senha, clique em "Recuperação de Senha" |

| Caso de Teste 	| CTU4 – Selecionar Categoria (Home Page - Receptor)	|
|:---:	|:---:	|
|Perfil | Receptor |
| Objetivo do Teste 	| Selecionar a categoria e estabelecimento com Alimento e Roupa disponível |
| Passos 	| Acesse o navegador, clique no botão "Entrar", preencha o campo de e-mail, preencha o campo da senha, clique em "Login", selecione "Categoria" |

| Caso de Teste 	| CTU5 – Agendamento (Home Page - Receptor)	|
|:---:	|:---:	|
|Perfil | Receptor |
| Objetivo do Teste 	| Agendamento no ponto de Coleta com data, horario e local |
| Passos 	| Acesse o navegador, clique no botão "Entrar", preencha o campo de e-mail, preencha o campo da senha, clique em "Login", selecionar "Categoria", clique em "Agendar" |

| Caso de Teste 	| CTU6 – Ratida em Coleta (Home Page - Receptor)	|
|:---:	|:---:	|
|Perfil | Receptor |
| Objetivo do Teste 	| Retirada no ponto de Coleta com data, horario e local com Código para a retirada|
| Passos 	|  Acesse o navegador, clique no botão "Entrar", preencha o campo de e-mail, preencha o campo da senha, clique em "Login", selecionar "Categoria", clique em "Agendar" selecione a data, horário e local, clique "Finalizar  Retirada" |


## Métodos de coleta de dados

Os dados coletados devem ajudar a entender a experiência dos usuários e os dados podem ser coletados por observação direta incluindo métricas quantitativas (quantidade de cliques, número de erros, tempo gasto para cada tarefa etc.), métricas qualitativas (dificuldades, comentários etc.) e questionários pós-teste (A interface foi fácil de entender? Você encontrou dificuldades em alguma etapa? O que poderia ser melhorado?)

Para cada voluntário do teste, é fundamental coletar e apresentar todos os dados/métricas previamente definidos, mas não se esqueça: atendendo à LGPD (Lei Geral de Proteção de Dados), nenhum dado sensível, que permita identificar o voluntário, deverá ser apresentado).

As referências abaixo irão auxiliá-lo na geração do artefato "Plano de Testes de Usabilidade".

> **Links Úteis**:
>
> - [Teste De Usabilidade: O Que É e Como Fazer Passo a Passo (neilpatel.com)](https://neilpatel.com/br/blog/teste-de-usabilidade/)
> - [Teste de usabilidade: tudo o que você precisa saber! | by Jon Vieira | Aela.io | Medium](https://medium.com/aela/teste-de-usabilidade-o-que-voc%C3%AA-precisa-saber-39a36343d9a6/)
> - [Planejando testes de usabilidade: o que (e o que não) fazer | iMasters](https://imasters.com.br/design-ux/planejando-testes-de-usabilidade-o-que-e-o-que-nao-fazer/)
> - [Ferramentas de Testes de Usabilidade](https://www.usability.gov/how-to-and-tools/resources/templates.html)
