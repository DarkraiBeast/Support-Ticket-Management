
import { useState } from "react";
import { login, register } from "../services/authService";
import { useNavigate } from "react-router-dom";


function Login() {
    const navigate = useNavigate();
    const [isRegister, setIsRegister] = useState(false);

    const [name, setName] = useState("");
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");

    const [showPassword, setShowPassword] = useState(false);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");

    // login
    const handleLogin = async (e) => {
        e.preventDefault();

        try {
            const user = await login(email, password);

            if (user.role === "Admin") {
                navigate("/dashboard");
            } else {
                navigate("/dashboard");
            }
        } catch (error) {
            setError(error.message);
        }
    };


    // register 
    const handleRegister = async (e) => {
        e.preventDefault();

        try {
            setLoading(true);
            setError("");
            setSuccess("");

            await register(name, email, password);

            setSuccess("Account created successfully! Please login.");

            // Switch to login form
            setIsRegister(false);
            setPassword("");
            setName("");

        } catch (error) {
            setError(error.message);
        } finally {
            setLoading(false);
        }
    };

    const switchForm = () => {
        setIsRegister(!isRegister);
        setError("");
        setSuccess("");
        setPassword("");
    };

    return (
        <div className="login-container">


            <div className="login-left">

                <div className="brand">
                    <div className="brand-icon">S</div>
                    <span>Support Ticket Management System</span>
                </div>

                <div className="welcome-content">

                    <p>
                        Manage your support requests, track their
                        progress and get the assistance you need,
                        all in one place.
                    </p>

                    <div className="feature-list">
                        <div>✓ Easy ticket management</div>
                        <div>✓ Real-time status updates</div>
                        <div>✓ Dedicated support team</div>
                    </div>

                </div>

                <div className="left-footer">
                </div>

            </div>



            <div className="login-right">

                <div className="login-card">

                    <div className="login-heading">

                        <h2> {isRegister ? "Create your account" : "Welcome back!"} </h2>

                        <p>
                            {isRegister
                                ? "Enter your details to get started."
                                : "Enter your credentials to access your account."
                            }
                        </p>

                    </div>

                    <form onSubmit={isRegister ? handleRegister : handleLogin}>


                        {isRegister && (
                            <div className="form-group">
                                <label>Full Name</label>

                                <input
                                    type="text"
                                    placeholder="Enter your full name"
                                    value={name}
                                    onChange={(e) => setName(e.target.value)}
                                    required
                                />
                            </div>
                        )}


                        <div className="form-group">
                            <label>Email Address</label>

                            <input
                                type="email"
                                placeholder="Enter your email"
                                value={email}
                                onChange={(e) => setEmail(e.target.value)}
                                required
                            />
                        </div>


                        <div className="form-group">
                            <label>Password</label>

                            <div className="password-field">

                                <input
                                    type={showPassword ? "text" : "password"}
                                    placeholder="Enter your password"
                                    value={password}
                                    onChange={(e) => setPassword(e.target.value)}
                                    required
                                    minLength={6}
                                />

                                <button
                                    type="button"
                                    className="show-password"
                                    onClick={() => setShowPassword(!showPassword)}
                                >
                                    {showPassword ? "Hide" : "Show"}
                                </button>

                            </div>
                        </div>


                        {error && (
                            <p className="error-message">{error}</p>
                        )}

                        {success && (
                            <p className="success-message">{success}</p>
                        )}


                        <button type="submit" className="login-button" disabled={loading}>
                            {loading
                                ? "Please wait..."
                                : isRegister
                                    ? "Create Account"
                                    : "Sign In"
                            }
                        </button>

                    </form>


                    <div className="register-link">

                        {isRegister
                            ? "Already have an account?"
                            : "Don't have an account?"
                        }

                        <button
                            type="button"
                            className="switch-form-button"
                            onClick={switchForm}
                        >
                            {isRegister ? " Sign In" : " Create account"}
                        </button>

                    </div>

                </div>

            </div>

        </div>
    );
}

export default Login;
