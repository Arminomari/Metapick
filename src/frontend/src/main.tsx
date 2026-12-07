import React from 'react';
import ReactDOM from 'react-dom/client';
import App from './App';
import './index.css';
import './styles/vyrle.css';
import './styles/vyrle.extra.css';
import './styles/ds.css';
import { initNativeApp } from './lib/native';

initNativeApp();

ReactDOM.createRoot(document.getElementById('root')!).render(
  <React.StrictMode>
    <App />
  </React.StrictMode>,
);
