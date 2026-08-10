import { Injectable } from "@angular/core";
import { IColunaTabela } from "../../shared/components/tabela-dinamica/tabela-dinamica.component";

@Injectable({
    providedIn: 'root'
})
export class TemplateTableService {
    criarColunasTabelaResumida(): IColunaTabela[] {
        return [
            { key: 'nome', label: 'Nome', bool: false }
        ]
    }

    criarColunasTabelaCompleta(): IColunaTabela[] {
        return [
            { key: 'id', label: 'Id', bool: false },
            { key: 'nome', label: 'Nome', bool: false }
        ]
    }
}
