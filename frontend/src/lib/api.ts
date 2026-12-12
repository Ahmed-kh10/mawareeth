import axios from 'axios';

export const api = axios.create({
  baseURL: 'https://mawareeth.runasp.net/api',
  headers: {
    'Content-Type': 'application/json',
  },
});
