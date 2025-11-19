export interface IServer {
  protocol?: "http" | "https" | "ws";
  server?: string;
  port?: number;
  base: string;
}

export type IApi = {
  [key: string]: { [key: string]: string }[];
};
