
import './History.css'

function History({ history, onClear, onDelete, onSelect }) {
  const handleClear = async () => {
    try {
      const response = await fetch('https://localhost:7094/api/history', {
        method: 'DELETE',
      })

      if (!response.ok) {
        throw new Error('Failed to clear history')
      }

      onClear()
    } catch (error) {
      console.error('Error clearing history:', error)
    }
  }

  const handleDelete = async (id) => {
    try {
      const response = await fetch(`https://localhost:7094/api/history/${id}`, {
        method: 'DELETE',
      })

      if (!response.ok) {
        throw new Error('Failed to delete request')
      }

      onDelete(id)
    } catch (error) {
      console.error('Error deleting request:', error)
    }
  }

  return (
    <aside className="sidebar">
      <div className="sidebar-header">
        <h2>History</h2>

        {history.length > 0 && (
          <button
            className="clear-history"
            onClick={handleClear}
            title="Clear history"
          >
            Clear
          </button>
        )}
      </div>

      <div className="history-list">
        {history.length === 0 ? (
          <p>No requests yet</p>
        ) : (
          history.map((request) => (
            <div
              className="history-item"
              key={request.id}
              onClick={() => onSelect(request)}
            >
              <span className="history-method">{request.method}</span>
              <span className="history-url">{request.url}</span>
              <span className="history-status">{request.statusCode}</span>

              <div className="history-item-actions">
                <button
                  className="delete-history"
                  onClick={(e) => {
                    e.stopPropagation()
                    handleDelete(request.id)
                  }}
                  title="Delete request"
                >
                  ×
                </button>
              </div>
            </div>
          ))
        )}
      </div>
    </aside>
  )
}

export default History
