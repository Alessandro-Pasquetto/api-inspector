
import { useEffect, useState } from 'react'
import './App.css'

import History from './components/history/History'
import Request from './components/request/Request'
import Response from './components/response/Response'

function App() {
  const [response, setResponse] = useState(null)
  const [history, setHistory] = useState([])
  const [refreshHistory, setRefreshHistory] = useState(0)

  useEffect(() => {
    async function fetchHistory() {
      try {
        const result = await fetch('https://localhost:7094/api/history')

        if (!result.ok) {
          throw new Error('Failed to retrieve history')
        }

        const data = await result.json()
        setHistory(data)
      } catch (error) {
        console.error('Error fetching history:', error)
      }
    }

    fetchHistory()
  }, [refreshHistory])

  return (
    <div className="app">
      <header className="app-header">
        <h1>API Inspector</h1>
      </header>

      <div className="app-container">
        <History
          history={history}
          onClear={() => setHistory([])}
          onDelete={(id) => setHistory(prev => prev.filter(request => request.id !== id))}
        />

        <main className="main-content">
          <Request
            onResponse={setResponse}
            onRequestSent={() => setRefreshHistory(prev => prev + 1)}
          />
          <Response response={response} />
        </main>
      </div>
    </div>
  )
}

export default App
