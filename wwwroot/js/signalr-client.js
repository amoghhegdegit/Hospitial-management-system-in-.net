// SignalR Client for Real-time Updates
class HospitalSignalRClient {
    constructor() {
        this.connection = null;
        this.isConnected = false;
        this.reconnectAttempts = 0;
        this.maxReconnectAttempts = 5;
        this.notifications = [];
        this.init();
    }

    async init() {
        try {
            // Create SignalR connection
            this.connection = new signalR.HubConnectionBuilder()
                .withUrl('/notificationHub')
                .withAutomaticReconnect({
                    nextRetryDelayInMilliseconds: retryContext => {
                        if (retryContext.previousRetryCount < 3) {
                            return Math.random() * 10000;
                        } else {
                            return null; // Stop retrying
                        }
                    }
                })
                .build();

            // Set up event handlers
            this.setupEventHandlers();

            // Start connection
            await this.startConnection();
        } catch (error) {
            console.error('Error initializing SignalR:', error);
        }
    }

    setupEventHandlers() {
        // Connection events
        this.connection.onclose(async () => {
            this.isConnected = false;
            console.log('SignalR connection closed');
            this.updateConnectionStatus(false);
        });

        this.connection.onreconnecting(() => {
            console.log('SignalR reconnecting...');
            this.updateConnectionStatus(false, 'Reconnecting...');
        });

        this.connection.onreconnected(() => {
            console.log('SignalR reconnected');
            this.isConnected = true;
            this.updateConnectionStatus(true);
        });

        // Notification events
        this.connection.on('ReceiveNotification', (notification) => {
            this.handleNotification(notification);
        });

        // Dashboard updates
        this.connection.on('UpdateDashboardStats', (stats) => {
            this.updateDashboardStats(stats);
        });

        // Appointment events
        this.connection.on('AppointmentChanged', (changeType, appointment) => {
            this.handleAppointmentChange(changeType, appointment);
        });

        // Patient events
        this.connection.on('PatientUpdated', (updateType, patient) => {
            this.handlePatientUpdate(updateType, patient);
        });

        // Emergency alerts
        this.connection.on('EmergencyAlert', (alert) => {
            this.handleEmergencyAlert(alert);
        });
    }

    async startConnection() {
        try {
            await this.connection.start();
            this.isConnected = true;
            console.log('SignalR connected successfully');
            this.updateConnectionStatus(true);
        } catch (error) {
            console.error('Error starting SignalR connection:', error);
            this.updateConnectionStatus(false, 'Connection failed');
            
            // Retry connection
            if (this.reconnectAttempts < this.maxReconnectAttempts) {
                this.reconnectAttempts++;
                setTimeout(() => this.startConnection(), 5000);
            }
        }
    }

    handleNotification(notification) {
        console.log('Received notification:', notification);
        
        // Add to notifications array
        this.notifications.unshift(notification);
        
        // Update notification badge
        this.updateNotificationBadge();
        
        // Show toast notification
        this.showToastNotification(notification);
        
        // Update notification center
        this.updateNotificationCenter(notification);
        
        // Play notification sound for high priority
        if (notification.priority === 'high') {
            this.playNotificationSound();
        }
    }

    updateDashboardStats(stats) {
        console.log('Updating dashboard stats:', stats);
        
        // Update statistics cards
        const statElements = {
            'total-patients': stats.totalPatients,
            'today-appointments': stats.todayAppointments,
            'active-doctors': stats.activeDoctors,
            'emergency-cases': stats.emergencyCases
        };
        
        Object.entries(statElements).forEach(([id, value]) => {
            const element = document.getElementById(id);
            if (element) {
                // Animate the number change
                this.animateNumber(element, parseInt(element.textContent) || 0, value);
            }
        });
        
        // Update last updated timestamp
        const lastUpdatedElement = document.getElementById('last-updated');
        if (lastUpdatedElement) {
            lastUpdatedElement.textContent = `Last updated: ${new Date(stats.lastUpdated).toLocaleTimeString()}`;
        }
    }

    handleAppointmentChange(changeType, appointment) {
        console.log('Appointment changed:', changeType, appointment);
        
        // Refresh appointment calendar if visible
        if (typeof refreshAppointmentCalendar === 'function') {
            refreshAppointmentCalendar();
        }
        
        // Update appointment list if visible
        if (typeof refreshAppointmentList === 'function') {
            refreshAppointmentList();
        }
        
        // Show visual indicator
        this.showChangeIndicator('appointment', changeType);
    }

    handlePatientUpdate(updateType, patient) {
        console.log('Patient updated:', updateType, patient);
        
        // Refresh patient list if visible
        if (typeof refreshPatientList === 'function') {
            refreshPatientList();
        }
        
        // Show visual indicator
        this.showChangeIndicator('patient', updateType);
    }

    handleEmergencyAlert(alert) {
        console.log('Emergency alert:', alert);
        
        // Show emergency modal
        this.showEmergencyModal(alert);
        
        // Play urgent sound
        this.playEmergencySound();
        
        // Flash the page
        this.flashEmergencyIndicator();
    }

    showToastNotification(notification) {
        // Create toast element
        const toast = document.createElement('div');
        toast.className = `toast align-items-center text-white bg-${this.getBootstrapColor(notification.type)} border-0`;
        toast.setAttribute('role', 'alert');
        toast.innerHTML = `
            <div class="d-flex">
                <div class="toast-body">
                    <strong>${notification.title}</strong><br>
                    ${notification.message}
                </div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
            </div>
        `;
        
        // Add to toast container
        let toastContainer = document.getElementById('toast-container');
        if (!toastContainer) {
            toastContainer = document.createElement('div');
            toastContainer.id = 'toast-container';
            toastContainer.className = 'toast-container position-fixed top-0 end-0 p-3';
            toastContainer.style.zIndex = '9999';
            document.body.appendChild(toastContainer);
        }
        
        toastContainer.appendChild(toast);
        
        // Show toast
        const bsToast = new bootstrap.Toast(toast, {
            autohide: notification.priority === 'high' ? false : true,
            delay: 5000
        });
        bsToast.show();
        
        // Remove toast element after it's hidden
        toast.addEventListener('hidden.bs.toast', () => {
            toast.remove();
        });
    }

    updateNotificationBadge() {
        const badge = document.getElementById('notification-badge');
        if (badge) {
            const unreadCount = this.notifications.filter(n => !n.read).length;
            badge.textContent = unreadCount > 99 ? '99+' : unreadCount;
            badge.style.display = unreadCount > 0 ? 'inline' : 'none';
        }
    }

    updateNotificationCenter(notification) {
        const notificationList = document.getElementById('notification-list');
        if (notificationList) {
            const notificationElement = this.createNotificationElement(notification);
            notificationList.insertBefore(notificationElement, notificationList.firstChild);
            
            // Limit to 50 notifications
            while (notificationList.children.length > 50) {
                notificationList.removeChild(notificationList.lastChild);
            }
        }
    }

    createNotificationElement(notification) {
        const div = document.createElement('div');
        div.className = `notification-item ${notification.read ? '' : 'unread'}`;
        div.innerHTML = `
            <div class="d-flex align-items-start">
                <div class="notification-icon me-3">
                    <i class="fas ${this.getNotificationIcon(notification.type)} text-${this.getBootstrapColor(notification.type)}"></i>
                </div>
                <div class="flex-grow-1">
                    <h6 class="mb-1">${notification.title}</h6>
                    <p class="mb-1 text-muted small">${notification.message}</p>
                    <small class="text-muted">${this.formatTime(notification.time)}</small>
                </div>
                ${notification.priority === 'high' ? '<span class="badge bg-danger">High</span>' : ''}
            </div>
        `;
        return div;
    }

    animateNumber(element, from, to) {
        const duration = 1000;
        const startTime = performance.now();
        
        const animate = (currentTime) => {
            const elapsed = currentTime - startTime;
            const progress = Math.min(elapsed / duration, 1);
            
            const current = Math.round(from + (to - from) * progress);
            element.textContent = current.toLocaleString();
            
            if (progress < 1) {
                requestAnimationFrame(animate);
            }
        };
        
        requestAnimationFrame(animate);
    }

    showChangeIndicator(type, changeType) {
        const indicator = document.createElement('div');
        indicator.className = 'change-indicator';
        indicator.innerHTML = `<i class="fas fa-sync-alt"></i> ${type} ${changeType}`;
        indicator.style.cssText = `
            position: fixed;
            top: 20px;
            right: 20px;
            background: #28a745;
            color: white;
            padding: 10px 15px;
            border-radius: 5px;
            z-index: 9998;
            animation: slideIn 0.3s ease-out;
        `;
        
        document.body.appendChild(indicator);
        
        setTimeout(() => {
            indicator.style.animation = 'slideOut 0.3s ease-in';
            setTimeout(() => indicator.remove(), 300);
        }, 3000);
    }

    showEmergencyModal(alert) {
        const modal = document.createElement('div');
        modal.className = 'modal fade';
        modal.innerHTML = `
            <div class="modal-dialog modal-dialog-centered">
                <div class="modal-content border-danger">
                    <div class="modal-header bg-danger text-white">
                        <h5 class="modal-title"><i class="fas fa-exclamation-triangle"></i> Emergency Alert</h5>
                        <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
                    </div>
                    <div class="modal-body">
                        <p><strong>Message:</strong> ${alert.message}</p>
                        <p><strong>Location:</strong> ${alert.location}</p>
                        <p><strong>Time:</strong> ${new Date(alert.timestamp).toLocaleString()}</p>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Acknowledge</button>
                    </div>
                </div>
            </div>
        `;
        
        document.body.appendChild(modal);
        const bsModal = new bootstrap.Modal(modal);
        bsModal.show();
        
        modal.addEventListener('hidden.bs.modal', () => {
            modal.remove();
        });
    }

    flashEmergencyIndicator() {
        document.body.style.animation = 'emergencyFlash 0.5s ease-in-out 3';
        setTimeout(() => {
            document.body.style.animation = '';
        }, 1500);
    }

    playNotificationSound() {
        // Create and play notification sound
        const audio = new Audio('data:audio/wav;base64,UklGRnoGAABXQVZFZm10IBAAAAABAAEAQB8AAEAfAAABAAgAZGF0YQoGAACBhYqFbF1fdJivrJBhNjVgodDbq2EcBj+a2/LDciUFLIHO8tiJNwgZaLvt559NEAxQp+PwtmMcBjiR1/LMeSwFJHfH8N2QQAoUXrTp66hVFApGn+DyvmwhBSuBzvLZiTYIG2m98OScTgwOUarm7blmGgU7k9n1unEiBC13yO/eizEIHWq+8+OWT');
        audio.volume = 0.3;
        audio.play().catch(() => {});
    }

    playEmergencySound() {
        // Create and play emergency sound
        const audio = new Audio('data:audio/wav;base64,UklGRnoGAABXQVZFZm10IBAAAAABAAEAQB8AAEAfAAABAAgAZGF0YQoGAACBhYqFbF1fdJivrJBhNjVgodDbq2EcBj+a2/LDciUFLIHO8tiJNwgZaLvt559NEAxQp+PwtmMcBjiR1/LMeSwFJHfH8N2QQAoUXrTp66hVFApGn+DyvmwhBSuBzvLZiTYIG2m98OScTgwOUarm7blmGgU7k9n1unEiBC13yO/eizEIHWq+8+OWT');
        audio.volume = 0.7;
        audio.play().catch(() => {});
    }

    updateConnectionStatus(connected, message = '') {
        const statusElement = document.getElementById('connection-status');
        if (statusElement) {
            statusElement.className = `connection-status ${connected ? 'connected' : 'disconnected'}`;
            statusElement.innerHTML = `
                <i class="fas ${connected ? 'fa-wifi' : 'fa-wifi-slash'}"></i>
                ${message || (connected ? 'Connected' : 'Disconnected')}
            `;
        }
    }

    getBootstrapColor(type) {
        const colors = {
            'info': 'info',
            'success': 'success',
            'warning': 'warning',
            'error': 'danger',
            'emergency': 'danger',
            'appointment': 'primary',
            'patient': 'info',
            'lab': 'warning'
        };
        return colors[type] || 'info';
    }

    getNotificationIcon(type) {
        const icons = {
            'info': 'fa-info-circle',
            'success': 'fa-check-circle',
            'warning': 'fa-exclamation-triangle',
            'error': 'fa-times-circle',
            'emergency': 'fa-exclamation-triangle',
            'appointment': 'fa-calendar',
            'patient': 'fa-user',
            'lab': 'fa-flask'
        };
        return icons[type] || 'fa-bell';
    }

    formatTime(time) {
        const now = new Date();
        const notificationTime = new Date(time);
        const diff = now - notificationTime;
        
        if (diff < 60000) return 'Just now';
        if (diff < 3600000) return `${Math.floor(diff / 60000)}m ago`;
        if (diff < 86400000) return `${Math.floor(diff / 3600000)}h ago`;
        return notificationTime.toLocaleDateString();
    }

    // Public methods
    async sendNotification(userId, title, message, type = 'info') {
        if (this.isConnected) {
            try {
                await this.connection.invoke('SendNotificationToUser', userId, { title, message, type });
            } catch (error) {
                console.error('Error sending notification:', error);
            }
        }
    }

    markNotificationAsRead(notificationId) {
        const notification = this.notifications.find(n => n.id === notificationId);
        if (notification) {
            notification.read = true;
            this.updateNotificationBadge();
        }
    }

    clearAllNotifications() {
        this.notifications.forEach(n => n.read = true);
        this.updateNotificationBadge();
        
        const notificationList = document.getElementById('notification-list');
        if (notificationList) {
            notificationList.innerHTML = '<div class="text-center text-muted p-3">No notifications</div>';
        }
    }
}

// Initialize SignalR client when DOM is loaded
document.addEventListener('DOMContentLoaded', () => {
    window.hospitalSignalR = new HospitalSignalRClient();
});

// Add CSS animations
const style = document.createElement('style');
style.textContent = `
    @keyframes slideIn {
        from { transform: translateX(100%); opacity: 0; }
        to { transform: translateX(0); opacity: 1; }
    }
    
    @keyframes slideOut {
        from { transform: translateX(0); opacity: 1; }
        to { transform: translateX(100%); opacity: 0; }
    }
    
    @keyframes emergencyFlash {
        0%, 100% { background-color: transparent; }
        50% { background-color: rgba(220, 53, 69, 0.1); }
    }
    
    .notification-item {
        padding: 12px;
        border-bottom: 1px solid #eee;
        transition: background-color 0.2s;
    }
    
    .notification-item:hover {
        background-color: #f8f9fa;
    }
    
    .notification-item.unread {
        background-color: #e3f2fd;
        border-left: 4px solid #2196f3;
    }
    
    .connection-status {
        position: fixed;
        bottom: 20px;
        right: 20px;
        padding: 8px 12px;
        border-radius: 20px;
        font-size: 12px;
        z-index: 9997;
        transition: all 0.3s;
    }
    
    .connection-status.connected {
        background-color: #28a745;
        color: white;
    }
    
    .connection-status.disconnected {
        background-color: #dc3545;
        color: white;
    }
`;
document.head.appendChild(style);