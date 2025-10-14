// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
function createVirtualKeyboard() {
    const keysLayout = [
        "q w e r t y u i o p",
        "a s d f g h j k l",
        "Enter z x c v b n m Backspace"
    ];

    const keyboardContainer = document.getElementById("virtual-keyboard");

    keysLayout.forEach(row => {
        row.split(" ").forEach(key => {
            const keyButton = document.createElement("button");
            keyButton.textContent = key === "Backspace" ? "⌫" : key;
            keyButton.className = "key";
            if (key === "Enter" || key === "Backspace") {
                keyButton.classList.add("wide");
            }
            keyButton.dataset.key = key;
            keyboardContainer.appendChild(keyButton);
        });
    });
}
function atualizarEstadoCelulas(currentRow, maxTentativas) {
    const todasLinhas = document.querySelectorAll(".linha");
    todasLinhas.forEach((linha, index) => {
        const cells = linha.querySelectorAll(".cell");

        // Marcar linha ativa e remover de outras
        if (index === currentRow) {
            linha.classList.add("ativa");
        } else {
            linha.classList.remove("ativa");
        }

        cells.forEach(cell => {
            // Remove classes anteriores
            cell.classList.remove("faltaPreencher");

            if (index > currentRow && index < maxTentativas) {
                cell.classList.add("faltaPreencher");
            }
        });
    });
}
function highlightCell() {
    const linhas = document.querySelectorAll(".linha");
    const linha = linhas[currentRow];
    if (!linha) return;

    const cells = linha.querySelectorAll(".cell");
    // Remove classe ativa de todas as células de todas as linhas
    document.querySelectorAll(".cell.ativa").forEach(cell => {
        cell.classList.remove("ativa");
    });

    // Adiciona a classe ativa apenas na célula atual
    if (cells[currentCellIndex]) {
        cells[currentCellIndex].classList.add("ativa");
    }
}
function handleKeyPress(key) {
    const linhasAtivas = document.querySelector(".linha.ativa");
    const celulasAtivas = linhasAtivas.querySelectorAll(".cell");


    if (key === "ArrowLeft") {
        if (currentCellIndex > 0) {
            currentCellIndex--;
        }
    }
    else if (key === "ArrowRight") {
        if (currentCellIndex < maxLetters - 1) {
            currentCellIndex++;
        }
    }
    else if (key === "Backspace") {
        if (currentCellIndex > 0) {
            updateCell(currentRow, currentCellIndex, "");
            currentCellIndex--;
        } else if (currentCellIndex === 0) {
            updateCell(currentRow, 0, ""); // só apaga se a primeira célula tiver algo
        }
    }
    else if (key === "Enter") {
        let celulasPreenchidas = 0
        celulasAtivas.forEach(cell => {
            cell.textContent.trim() === "" ? 0 : celulasPreenchidas++; // remove o espaço em branco se houver"
        });

        if (celulasPreenchidas === maxLetters) {
            enviarTentativa();
        }
        //if (currentCellIndex === maxLetters - 1) {
        //    enviarTentativa();

        //}
    }
    else {
        if (currentCellIndex <= maxLetters - 1) {
            if (currentCellIndex === maxLetters - 1) {
                updateCell(currentRow, currentCellIndex, key.toUpperCase());
            } else {
                updateCell(currentRow, currentCellIndex, key.toUpperCase());
                currentCellIndex++;
            }
        }
    }
    highlightCell();

}
function updateCell(rowIndex, cellIndex, letter) {
    let row = document.querySelectorAll(".board")[0].querySelectorAll(".linha")[rowIndex];
    let cell = row.querySelectorAll(".cell")[cellIndex];

    if (cell.textContent.trim() === "" && letter === "") {
        if (cellIndex - 1 >= 0) {
            cell = row.querySelectorAll(".cell")[cellIndex - 1];
        }
    }

    cell.textContent = letter;
}
async function enviarTentativa() {
    const row = document.querySelectorAll(".board")[0].querySelectorAll(".linha")[currentRow];

    let tentativa = "";
    row.querySelectorAll(".cell").forEach(cell => {
        tentativa += cell.textContent;
    });

    if (tentativa.length !== maxLetters) return;

    try {
        const response = await fetch("/Letrando/EnviarTentativa", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({ tentativa: tentativa })
        });
        const resultado = await response.json();
        aplicarResultadoLinha(resultado);
        //atualizarTecladoComTentativa(resultado);

        currentRow++;
        atualizarEstadoCelulas(currentRow, maxTentativa);

        currentCellIndex = 0;
        highlightCell();


    } catch (error) {

    }


}
function atualizarTecladoComTentativa(tentativaModel) {
    tentativaModel.letras.forEach((letraObj, index) => {
        const letra = letraObj.letra.toLowerCase();
        const status = letraObj.status;

        const keyButton = document.querySelector(`button[data-key="${letra}"]`);
        if (!keyButton) return;

        if (keyButton.classList.contains("correta")) return;
        if (keyButton.classList.contains("posicaoErrada") && status === "errada") return;

        keyButton.classList.remove("correta", "posicaoErrada", "errada");

        keyButton.classList.add(status);

    });
}
function aplicarResultadoLinha(tentativaModel) {
    debugger;
    const rows = document.querySelectorAll(".board")[0].querySelectorAll(".linha")[currentRow];

    let quantidadeAcertos = 0;

    const cells = rows.querySelectorAll(".cell");

    cells.forEach((cell, index) => {

        const letraObj = tentativaModel.letras[index];
        const letra = letraObj.letra.toLowerCase();
        const status = letraObj.status;
        const keyButton = document.querySelector(`button[data-key="${letra}"]`);

        cell.textContent = letraObj.letra;

        if (letraObj.status === "correta") {
            quantidadeAcertos++;
        }

        setTimeout(() => {
            cell.classList.remove("correta", "posicaoErrada", "errada");
            cell.classList.add("pop");
            cell.classList.add(letraObj.status);

            if (keyButton) {
                const jaCorreta = keyButton.classList.contains("correta");
                const jaPosicaoErrada = keyButton.classList.contains("posicaoErrada");

                // Atualiza o status da tecla apenas se necessário
                const deveAtualizar =
                    (!jaCorreta && !jaPosicaoErrada) ||
                    (jaPosicaoErrada && status === "correta") ||
                    (!jaCorreta && status !== "errada");

                if (deveAtualizar) {
                    keyButton.classList.remove("correta", "posicaoErrada", "errada");
                    keyButton.classList.add(status);
                }
            }



        }, index * 300); // atraso entre cada letra
    });


    let quantidadeTentativasRestantes = maxTentativa - currentRow;


    if (quantidadeAcertos === maxLetters) {

        mostrarResultado("Vitória!");

    }


}
    function mostrarResultado(mensagem) {
        document.getElementById("mensagemResultado").textContent = mensagem;
        const modal = new bootstrap.Modal(document.getElementById('popupResultado'));
        modal.show();

        //document.getElementById("btnNovoJogo").onclick = function () {
        //    // Redirecionar, recarregar ou lógica de novo jogo
        //    location.reload(); // ou substitua por outra lógica
        //};
    }

