import React, { useState, useEffect } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { useLanguage } from '../context/LanguageContext';
import { useAuth } from '../context/AuthContext';
import { specializationService } from '../services/api';
import GoogleSignInButton from '../components/GoogleSignInButton';

const ROLES = [
  { key: 'Patient', label: 'Patient', icon: '👤' },
  { key: 'Doctor', label: 'Doctor', icon: '🩺' },
  { key: 'Receptionist', label: 'Receptionist', icon: '📋' },
  { key: 'Technician', label: 'Technician', icon: '🔬' },
];

const RegisterPage = () => {
  const { isRTL } = useLanguage();
  const { login, register, googleLogin, getDashboardRouteForUser } = useAuth();
  const navigate = useNavigate();

  const [formData, setFormData] = useState({
    fullName: '',
    email: '',
    password: '',
    confirmPassword: '',
    phone: '',
    nationalID: '',
    gender: '1',
    dateOfBirth: '',
    address: '',
    bloodType: '',
    specializationID: '',
    clinicName: '',
  });
  const [selectedRole, setSelectedRole] = useState('Patient');
  const [specializations, setSpecializations] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  useEffect(() => {
    const loadSpecializations = async () => {
      try {
        const data = await specializationService.getAll();
        const list = data || [];
        setSpecializations(list);
      } catch {
        setSpecializations([]);
      }
    };

    loadSpecializations();
  }, []);

  useEffect(() => {
    const firstSpec = specializations[0];
    const firstId = firstSpec?.specializationId || firstSpec?.specializationID || firstSpec?.id || '';
    if (selectedRole === 'Doctor' && !formData.specializationID && firstId) {
      setFormData((prev) => ({ ...prev, specializationID: String(firstId) }));
    }
  }, [selectedRole, specializations, formData.specializationID]);

  const handleInputChange = (e) => {
    const { name, value } = e.target;
    setFormData((prev) => ({
      ...prev,
      [name]: value,
    }));
  };

  const validateForm = () => {
    if (!formData.fullName || !formData.email || !formData.password) {
      setError('Please fill in all required fields');
      return false;
    }
    if (formData.password !== formData.confirmPassword) {
      setError('Passwords do not match');
      return false;
    }
    if (formData.password.length < 6) {
      setError('Password must be at least 6 characters');
      return false;
    }
    if (selectedRole === 'Patient' && !formData.nationalID) {
      setError('National ID is required');
      return false;
    }
    if (selectedRole === 'Doctor' && !formData.specializationID) {
      setError('Please select a specialization for doctor registration');
      return false;
    }
    return true;
  };

  const buildPayload = () => {
    if (selectedRole === 'Doctor') {
      return {
        fullName: formData.fullName,
        email: formData.email,
        password: formData.password,
        phone: formData.phone || null,
        SpecializationID: Number(formData.specializationID) || 0,
        ClinicName: formData.clinicName || null,
      };
    }

    if (selectedRole === 'Patient') {
      return {
        fullName: formData.fullName,
        email: formData.email,
        password: formData.password,
        phone: formData.phone || null,
        nationalID: formData.nationalID,
        gender: parseInt(formData.gender, 10),
        dateOfBirth: formData.dateOfBirth || null,
        address: formData.address || null,
        bloodType: formData.bloodType || null,
        role: 'Patient',
      };
    }

    return {
      fullName: formData.fullName,
      email: formData.email,
      password: formData.password,
      phone: formData.phone || null,
      role: selectedRole,
    };
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!validateForm()) return;

    try {
      setLoading(true);
      setError(null);

      const payload = buildPayload();

      await register(payload, selectedRole);
      const signedInUser = await login(formData.email, formData.password);
      navigate(getDashboardRouteForUser(signedInUser), { replace: true });
    } catch (error) {
      console.error('Registration failed:', error);
      const data = error.response?.data;
      let msg = '';
      if (typeof data === 'string') {
        msg = data;
      } else if (data?.errors) {
        msg = Object.values(data.errors).flat().join('. ');
      } else if (data?.title) {
        msg = data.title;
      } else {
        msg = error.message;
      }
      setError(msg || 'Registration failed. Please try again.');
    } finally {
      setLoading(false);
    }
  };

  const handleGoogleSuccess = async (idToken) => {
    try {
      setLoading(true);
      setError(null);
      const signedInUser = await googleLogin(idToken);
      navigate(getDashboardRouteForUser(signedInUser), { replace: true });
    } catch {
      setError('Google sign-up failed. Please try again.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div style={{ ...styles.container, direction: isRTL ? 'rtl' : 'ltr' }}>
      <div style={styles.card}>
        <h2 style={styles.header}>{selectedRole} Registration</h2>
        <p style={styles.subtitle}>Create your {selectedRole.toLowerCase()} account</p>

        {error && <div style={styles.error}>{error}</div>}

        <div style={styles.roleTabs}>
          {ROLES.map((role) => (
            <div
              key={role.key}
              onClick={() => setSelectedRole(role.key)}
              style={{
                ...styles.roleTab,
                ...(selectedRole === role.key ? styles.roleTabActive : {}),
              }}
            >
              <span style={styles.roleIcon}>{role.icon}</span>
              <span>{role.label}</span>
            </div>
          ))}
        </div>

        <form onSubmit={handleSubmit} style={styles.form}>
          <div style={styles.fieldGroup}>
            <label style={styles.label}>Full Name *</label>
            <input name="fullName" type="text" placeholder="Enter your name" style={styles.input} onChange={handleInputChange} required />
          </div>

          <div style={styles.fieldGroup}>
            <label style={styles.label}>Email Address *</label>
            <input name="email" type="email" placeholder="example@mail.com" style={styles.input} onChange={handleInputChange} required />
          </div>

          <div style={styles.fieldGroup}>
            <label style={styles.label}>Password *</label>
            <input name="password" type="password" placeholder="********" style={styles.input} onChange={handleInputChange} required />
          </div>

          <div style={styles.fieldGroup}>
            <label style={styles.label}>Confirm Password *</label>
            <input name="confirmPassword" type="password" placeholder="********" style={styles.input} onChange={handleInputChange} required />
          </div>

          <div style={styles.fieldGroup}>
            <label style={styles.label}>Phone Number</label>
            <input name="phone" type="tel" placeholder="01xxxxxxxxx" style={styles.input} onChange={handleInputChange} />
          </div>

          {selectedRole === 'Patient' && (
            <>
              <div style={styles.fieldGroup}>
                <label style={styles.label}>National ID *</label>
                <input name="nationalID" type="text" placeholder="National ID" style={styles.input} onChange={handleInputChange} required />
              </div>

              <div style={styles.fieldGroup}>
                <label style={styles.label}>Gender</label>
                <select name="gender" value={formData.gender} onChange={handleInputChange} style={styles.input}>
                  <option value="1">Male</option>
                  <option value="2">Female</option>
                  <option value="3">Other</option>
                </select>
              </div>

              <div style={styles.fieldGroup}>
                <label style={styles.label}>Date of Birth</label>
                <input name="dateOfBirth" type="date" style={styles.input} onChange={handleInputChange} />
              </div>

              <div style={styles.fieldGroup}>
                <label style={styles.label}>Address</label>
                <input name="address" type="text" placeholder="Address" style={styles.input} onChange={handleInputChange} />
              </div>

              <div style={styles.fieldGroup}>
                <label style={styles.label}>Blood Type</label>
                <select name="bloodType" value={formData.bloodType} onChange={handleInputChange} style={styles.input}>
                  <option value="">Select Blood Type</option>
                  {['A+', 'A-', 'B+', 'B-', 'AB+', 'AB-', 'O+', 'O-'].map((type) => (
                    <option key={type} value={type}>{type}</option>
                  ))}
                </select>
              </div>
            </>
          )}

          {selectedRole === 'Doctor' && (
            <>
              <div style={styles.fieldGroup}>
                <label style={styles.label}>Specialization *</label>
                <select name="specializationID" value={formData.specializationID} onChange={handleInputChange} style={styles.input} required>
                  <option value="">Select specialization</option>
                  {specializations.length > 0 ? (
                    specializations.map((spec) => {
                      const id = spec.specializationId || spec.specializationID || spec.id;
                      const label = spec.name || spec.specializationName || spec.title || 'Specialization';
                      return (
                        <option key={id} value={id}>
                          {label}
                        </option>
                      );
                    })
                  ) : (
                    <option value="" disabled>No specializations available</option>
                  )}
                </select>
                <p style={styles.helperText}>Selected specialization: {formData.specializationID || 'none'}</p>
                {specializations.length === 0 && (
                  <p style={styles.helperText}>No specializations loaded yet. Please try again or contact support.</p>
                )}
              </div>

              <div style={styles.fieldGroup}>
                <label style={styles.label}>Clinic Name</label>
                <input name="clinicName" type="text" placeholder="Clinic Name" style={styles.input} onChange={handleInputChange} />
              </div>
            </>
          )}

          <button type="submit" style={styles.submitButton} disabled={loading}>
            {loading ? 'Registering...' : 'Register'}
          </button>

          <div style={styles.divider}>Or</div>
          <GoogleSignInButton
            text="signup_with"
            disabled={loading}
            onSuccess={handleGoogleSuccess}
            onError={(err) => setError(err.message || 'Google sign-up failed')}
          />
        </form>

        <div style={styles.footer}>
          Already have an account? <Link to="/login" style={styles.link}>Login here</Link>
        </div>
      </div>
    </div>
  );
};

const styles = {
  container: {
    minHeight: '100vh',
    background: 'radial-gradient(circle at top left, rgba(11,206,170,.14), transparent 22%), linear-gradient(180deg, #03111c 0%, #04111e 100%)',
    display: 'flex',
    justifyContent: 'center',
    alignItems: 'center',
    padding: '20px',
  },
  card: {
    backgroundColor: 'rgba(4,17,30,0.95)',
    padding: '34px',
    borderRadius: '24px',
    boxShadow: '0 30px 90px rgba(0,0,0,0.35)',
    width: '100%',
    maxWidth: '560px',
    color: '#e8f4f0',
    border: '1px solid rgba(11,206,170,0.18)',
  },
  header: { textAlign: 'center', marginBottom: '8px', color: '#f4fbfa', fontSize: '28px', fontWeight: '700' },
  subtitle: { textAlign: 'center', marginBottom: '20px', color: 'rgba(232,244,240,0.65)', fontSize: '14px' },
  roleTabs: {
    display: 'flex',
    gap: '8px',
    marginBottom: '24px',
    flexWrap: 'wrap',
    justifyContent: 'center',
  },
  roleTab: {
    display: 'flex',
    alignItems: 'center',
    gap: '6px',
    padding: '10px 18px',
    borderRadius: '12px',
    border: '1px solid rgba(11,206,170,0.2)',
    background: 'rgba(255,255,255,0.04)',
    color: 'rgba(232,244,240,0.6)',
    fontSize: '14px',
    fontWeight: '600',
    cursor: 'pointer',
    transition: 'all .2s',
  },
  roleTabActive: {
    background: 'rgba(11,206,170,0.15)',
    border: '1px solid #0bceaa',
    color: '#0bceaa',
  },
  roleIcon: { fontSize: '18px' },
  error: {
    backgroundColor: 'rgba(231, 76, 60, 0.1)',
    border: '1px solid #e74c3c',
    borderRadius: '8px',
    padding: '12px',
    marginBottom: '20px',
    color: '#e74c3c',
    fontSize: '14px',
    textAlign: 'center',
  },
  form: { display: 'flex', flexDirection: 'column' },
  fieldGroup: { marginBottom: '15px' },
  label: { display: 'block', marginBottom: '8px', fontSize: '14px', color: '#a7dcd7', fontWeight: '500' },
  helperText: { marginTop: '8px', fontSize: '13px', color: '#b2f7ec' },
  input: {
    width: '100%',
    padding: '14px',
    borderRadius: '12px',
    border: '1px solid rgba(11,206,170,0.2)',
    fontSize: '16px',
    boxSizing: 'border-box',
    color: '#e8f4f0',
    backgroundColor: 'rgba(255,255,255,0.04)',
    outline: 'none',
  },
  submitButton: {
    marginTop: '10px',
    padding: '14px',
    backgroundColor: '#0bceaa',
    color: '#04111e',
    border: 'none',
    borderRadius: '12px',
    fontSize: '18px',
    fontWeight: '700',
    cursor: 'pointer',
  },
  divider: { textAlign: 'center', margin: '20px 0', color: 'rgba(232,244,240,0.5)', fontSize: '14px' },
  footer: { textAlign: 'center', marginTop: '20px', fontSize: '14px', color: 'rgba(232,244,240,0.7)' },
  link: { color: '#0bceaa', textDecoration: 'none', fontWeight: '600' },
};

export default RegisterPage;
