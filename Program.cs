PessoaFisica pessoaFisica = new PessoaFisica();
pessoaFisica.nome = "Ulisses";
pessoaFisica.endereco = "Sim";
pessoaFisica.cpf = "001";

PessoaJuridica pessoaJuridica = new PessoaJuridica ();

pessoaJuridica.nome = "Ulisses";
pessoaJuridica.cnpj = "003";
pessoaJuridica.endereco = "Sim";

Conta conta = new Conta ();

conta.AbrirConta(pessoaFisica);
conta.AbrirConta (pessoaJuridica);

