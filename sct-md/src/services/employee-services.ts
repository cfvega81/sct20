import { inject } from "aurelia-dependency-injection";
import { HttpClient, json } from "aurelia-fetch-client";
import { Config } from "../components/config";
import { BaseService } from "./base-service";

@inject(HttpClient, Config)
export class EmployeeServices extends BaseService {
  constructor(httpClient: HttpClient, config: Config) {
    let c = config.get();
    super(httpClient, c, c.apis.employee.getPaginated);
  }

  current(): Promise<any> {
    return new Promise<any>((resolve, reject) => {
      this.httpClient
        .post(this.cfg.apis.employee.current)
        .then((response) => response.json())
        .then(this.handleError)
        .then((data) => resolve(data))
        .catch((error) => reject(error));
    });
  }

  getByEmail(email): Promise<any> {
    return new Promise<any>((resolve, reject) => {
      this.httpClient
        .post(`${this.cfg.apis.employee.getByEmail}/${email}`)
        .then((response) => response.json())
        .then(this.handleError)
        .then((data) => resolve(data))
        .catch((error) => reject(error));
    });
  }

  register(employee): Promise<any> {
    return new Promise((resolve, reject) => {
      this.httpClient
        .post(this.cfg.apis.employee.register, json(employee))
        .then((response) => response.json())
        .then(this.handleError)
        .then((data) => resolve(data))
        .catch((error) => reject(error));
    });
  }

  update(employee): Promise<any> {
    return new Promise((resolve, reject) => {
      this.httpClient
        .post(this.cfg.apis.employee.update, json(employee))
        .then((response) => response.json())
        .then(this.handleError)
        .then((data) => resolve(data))
        .catch((error) => reject(error));
    });
  }

  suspend(user_id): Promise<any> {
    return new Promise((resolve, reject) => {
      this.httpClient
        .post(this.cfg.apis.employee.suspend, json(user_id))
        .then((response) => response.json())
        .then(this.handleError)
        .then((data) => resolve(data))
        .catch((error) => reject(error));
    });
  }

  activate(user_id): Promise<any> {
    return new Promise((resolve, reject) => {
      this.httpClient
        .post(this.cfg.apis.employee.activate, json(user_id))
        .then((response) => response.json())
        .then(this.handleError)
        .then((data) => resolve(data))
        .catch((error) => reject(error));
    });
  }

  getAll(): Promise<any> {
    return new Promise((resolve, reject) => {
      this.httpClient
        .post(this.cfg.apis.employee.getAll)
        .then((response) => response.json())
        .then((data) => resolve(data))
        .catch((error) => reject(error));
    });
  }
}
