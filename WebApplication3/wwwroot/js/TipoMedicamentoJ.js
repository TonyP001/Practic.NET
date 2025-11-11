window.onload = function () {
    listarMedicina();   
};

try {
    async function listarMedicina() {
        var res = await fetch('TipoMedicamentoC/ListarMedicina');
        res = await res.json();
        alert(res);
        alert(JSON.stringify(res));
    }
} catch (e) { alert("Ocurrio un error"); }  
