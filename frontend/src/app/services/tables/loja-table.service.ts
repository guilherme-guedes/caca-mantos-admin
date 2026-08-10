import { Injectable } from "@angular/core";
import { IColunaTabela } from "../../shared/components/tabela-dinamica/tabela-dinamica.component";

@Injectable({
    providedIn: 'root'
})
export class LojaTableService {
    criarColunasTabelaResumida(): IColunaTabela[] {
        return [
            { key: 'nome', label: 'Nome', bool: false },
            { key: 'identificador', label: 'Identificador', bool: false }
        ]
    }

    criarColunasTabelaCompleta(): IColunaTabela[] {
        return [
            { key: 'nome', label: 'Nome', bool: false },
            { key: 'identificador', label: 'Identificador', bool: false },
            { key: 'ativa', label: 'Ativa', bool: true },
            { key: 'parceira', label: 'Parceira', bool: true }
        ]
    }
}
