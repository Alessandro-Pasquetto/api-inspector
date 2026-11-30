
import { useState } from 'react'
import './App.css'

import History from './components/History'
import Request from './components/Request'
import Response from './components/Response'

function App() {
  const [response, setResponse] = useState(null)
  
  return (
    <div className="app">
      <header className="app-header">
        <h1>API Inspector</h1>
      </header>

      <div className="app-container">
        <History />

        <main className="main-content">
          <Request onResponse={setResponse} />
          <Response response={response} />
        </main>
      </div>
    </div>
  )
}

export default App
