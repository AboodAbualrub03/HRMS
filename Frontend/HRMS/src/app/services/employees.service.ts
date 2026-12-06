import { inject, Service } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
@Service()
// @Injectable{
//     providedIn:'root'
// }
export class EmployeesService {


    // constructor(private _http:HttpClient)
    // {

    // }

    private _http = inject(HttpClient);// new HttpClient() 

    getByCriteria(){
        
        let params = new HttpParams();
        params = params.set("PositionId","");
        params = params.set("Name","");

        
       return this._http.get("https://localhost:7183/api/Employees",{params});
    
    }



}
