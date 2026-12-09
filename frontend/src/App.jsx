import { useEffect, useState } from 'react'
import './App.css'

import History from './components/history/History'
import Request from './components/request/Request'
import Response from './components/response/Response'

function App() {
  const [method, setMethod] = useState('GET')
  const [url, setUrl] = useState('')
  const [headers, setHeaders] = useState('{\n  \n}')
  const [body, setBody] = useState('{\n  \n}')
  const [response, setResponse] = useState(null)
  const [history, setHistory] = useState([])
  const [refreshHistory, setRefreshHistory] = useState(0)

  const handleClearRequest = () => {
    setMethod('GET')
    setUrl('')
    setHeaders('{\n  \n}')
    setBody('{\n  \n}')
    setResponse(null)
  }

  const handleSelectHistory = (request) => {
    setMethod(request.method)
    setUrl(request.url)

    const parsedHeaders = JSON.parse(request.requestHeaders || '{}')

    setHeaders(
      Object.keys(parsedHeaders).length === 0
        ? '{\n  \n}'
        : JSON.stringify(parsedHeaders, null, 2)
    )
    setBody(request.requestBody || '{\n  \n}')

    setResponse({
      statusCode: request.statusCode,
      reasonPhrase: request.reasonPhrase,
      durationMs: request.durationMs,
      headers: request.responseHeaders
        ? JSON.parse(request.responseHeaders)
        : {},
      body: request.responseBody,
      redirects: request.redirects
      ? JSON.parse(request.redirects)
      : []
    })
  }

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
          onSelect={handleSelectHistory}
        />

        <main className="main-content">
          <Request
            method={method}
            setMethod={setMethod}
            url={url}
            setUrl={setUrl}
            headers={headers}
            setHeaders={setHeaders}
            body={body}
            setBody={setBody}
            onResponse={setResponse}
            onRequestSent={() => setRefreshHistory(prev => prev + 1)}
            onClearRequest={handleClearRequest}
          />
          <Response response={response} />
        </main>
      </div>
    </div>
  )
}

export default App
