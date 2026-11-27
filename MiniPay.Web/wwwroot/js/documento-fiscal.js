(() => {
    const tipo = document.getElementById("TipoDocumento");
    const numero = document.getElementById("Documento");
    const rotulo = document.getElementById("rotulo-documento");

    if (!tipo || !numero || !rotulo) return;

    const somenteDigitos = valor => valor.replace(/\D/g, "");

    const formatarCpf = valor => somenteDigitos(valor).slice(0, 11)
        .replace(/(\d{3})(\d)/, "$1.$2")
        .replace(/(\d{3})(\d)/, "$1.$2")
        .replace(/(\d{3})(\d{1,2})$/, "$1-$2");

    const formatarCnpj = valor => somenteDigitos(valor).slice(0, 14)
        .replace(/(\d{2})(\d)/, "$1.$2")
        .replace(/(\d{3})(\d)/, "$1.$2")
        .replace(/(\d{3})(\d)/, "$1/$2")
        .replace(/(\d{4})(\d{1,2})$/, "$1-$2");

    const atualizar = () => {
        if (tipo.value === "1") {
            rotulo.textContent = "CPF";
            numero.placeholder = "000.000.000-00";
            numero.maxLength = 14;
            numero.disabled = false;
            numero.value = formatarCpf(numero.value);
        } else if (tipo.value === "2") {
            rotulo.textContent = "CNPJ";
            numero.placeholder = "00.000.000/0000-00";
            numero.maxLength = 18;
            numero.disabled = false;
            numero.value = formatarCnpj(numero.value);
        } else {
            rotulo.textContent = "Número do documento";
            numero.placeholder = "Selecione o tipo primeiro";
            numero.value = "";
            numero.disabled = true;
        }
    };

    tipo.addEventListener("change", atualizar);
    numero.addEventListener("input", () => {
        numero.value = tipo.value === "1" ? formatarCpf(numero.value) : formatarCnpj(numero.value);
    });
    atualizar();
})();
