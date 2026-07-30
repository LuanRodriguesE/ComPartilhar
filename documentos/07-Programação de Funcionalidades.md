# Programação de Funcionalidades (INCLUIR A PROGRAMAÇAÕ DE FUNCIONALIDADE EM PROFUNDIDADE)

<span style="color:red">Pré-requisitos: <a href="2-Especificação do Projeto.md"> Especificação do Projeto</a></span>, <a href="3-Projeto de Interface.md"> Projeto de Interface</a>, <a href="4-Metodologia.md"> Metodologia</a>, <a href="3-Projeto de Interface.md"> Projeto de Interface</a>, <a href="5-Arquitetura da Solução.md"> Arquitetura da Solução</a>

Nesta seção, a implementação do sistema descrita por meio dos requisitos funcionais e/ou não funcionais. Nesta seção, é essencial relacionar os requisitos atendidos com os artefatos criados (código fonte) e com o(s) responsável(is) pelo desenvolvimento de cada artefato a cada etapa. Nesta seção também deverão ser apresentadas, se necessário, as instruções para acesso e verificação da **implementação que deve estar funcional no ambiente de hospedagem, OBRIGATORIAMENTE, a partir da Etapa 03**.

**O que DEVE ser utilizado para o desenvolvimento da aplicação:**
- Microsoft Visual Studio (IDE de Codificação)
- HTML e CSS (frontend)
- Javascript (frontend)
- C# (backend)
- MySQL ou SQLServer(Base de Dados)
- Bootstrap (template responsivo para frontend)
- Github (documentação e controle de versão)

**O que NÃO PODE ser utilizado:**
- Template React (e qualquer outro template - exceto o Bootstrap)
- Qualquer outra liguagem de programação diferente de C#

A tabela a seguir é um exemplo de como ela deverá ser preenchida considerando os artefatos desenvolvidos.

|ID    | Descrição do Requisito  | Artefatos produzidos | Aluno(a) responsável |
|------|-----------------------------------------|----|----|
|RF-001| Exibir a landing page inicial do sistema com informações sobre a plataforma, destacando botões de acesso para doadores e receptores, além de seções explicando como funciona o processo de doação | LandingController.cs, Landing - Index.cshtml | Marlene |
|RF-002| Permitir que doadores e receptores realizem seu cadastro no sistema e sejam direcionados ao painel correspondente ao seu perfil. Permitir que os usuários consigam logar com os dados de cadastro | CadastroDoadoresController.cs, CadastroDoadores - Create.cshtml, CadastroDoadores - Login.cshtml, CadastroReceptoresController.cs, CadastroReceptor - Create.cshtml | Marlene |
|RF-003| Integração com provedor de email para envio de email de Boas Vindas ao realizar o cadastro do usuário.| EmailService.cs, ResendEmailService.cs | Marlene |
|RF-004| Permitir que o doador cadastre/publique uma doação informando título, descrição, itens, data/hora de vencimento, janela de retirada, quantidade e categoria | Doacao.cs, Categoria.cs, DoacoesController.cs, Create.cshtml | Paula |
|RF-005| Permitir que o doador visualize a lista de suas doações classificadas por status (Ativas, Reservadas, Retiradas, Canceladas, Expiradas) | Views/Doadores/MinhasDoacoes.cshtml, Views/Doadores/Index.cshtml, DoadoresController.cs| Bruno|
|RF-006| Permitir que o doador acesse um dashboard com métricas de suas doações (percentual doado, ranking de estabelecimentos e posição do seu estabelecimento) | Views/Doadores/MinhasMetricas.cshtml, DoadoresController.cs, Models/MetricasDoadorViewModel, Models/Doacao, Models/Doador, Models/Receptor, | Bruno|
|RF-010| Permitir que o receptor e doador edite seus dados cadastrais e faça logout na plataforma | DoadoresController.cs, ReceptoresController.cs, Doadores - Edit.cshtml e delete, Receptores - Edit.cshtml e delete | Graziele |
|RF-014|Permitir que receptores visualizem e avaliem os doadores e que os doadores visualizem o histórico de avaliações do estabelecimento | AvaliacoesController.cs, Models/Avaliacao.cs Views/Avaliacoes/Index.cshtml e Create.cshtml | Ariel |



# Instruções de acesso

Não deixe de informar o link onde a aplicação estiver disponível para acesso (por exemplo: https://adota-pet.herokuapp.com/src/index.html).

Se houver usuário de teste, o login e a senha também deverão ser informados aqui (por exemplo: usuário - admin / senha - admin).

O link e o usuário/senha descritos acima são apenas exemplos de como tais informações deverão ser apresentadas.

> **Links Úteis**:
>
> - [Trabalhando com HTML5 Local Storage e JSON](https://www.devmedia.com.br/trabalhando-com-html5-local-storage-e-json/29045)
> - [JSON Tutorial](https://www.w3resource.com/JSON)
> - [JSON Data Set Sample](https://opensource.adobe.com/Spry/samples/data_region/JSONDataSetSample.html)
> - [JSON - Introduction (W3Schools)](https://www.w3schools.com/js/js_json_intro.asp)
> - [JSON Tutorial (TutorialsPoint)](https://www.tutorialspoint.com/json/index.htm)
