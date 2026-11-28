// src/app/product.service.ts
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BuyersModels } from '../../share/models/BuyersModel';

@Injectable({ providedIn: 'root' })
export class BuyerConnection {
    private http = inject(HttpClient);
    private baseUrl = 'https://localhost:5192/Buyers'; // from environment.ts in real projects

    postBuyers(buyer:BuyersModels){
        return this.http.post(`${this.baseUrl}`, buyer);
    }

    getBuyers(){
        return this.http.get(`${this.baseUrl}`);
    }

    getBuyersById(id:number){
        return this.http.get(`${this.baseUrl}/${id}`);
    }

    // post /Buyers         OK
    // get /Buyers          OK
    // get /Buyers/{id}
    // post /Buyers/{id}
    // delete /Buyers/{id}
    // get /Buyers/Filters -> cancelado momentaneamente
}

/*

post(url: string, body: any | null, options: { observe?: "body"; responseType: "arraybuffer"; } & HttpClientCommonOptions): Observable<ArrayBuffer>
*/