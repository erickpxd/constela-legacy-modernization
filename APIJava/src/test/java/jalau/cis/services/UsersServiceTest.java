package jalau.cis.services;

import jalau.cis.models.User;
import jalau.cis.repositories.UserRepository;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.mockito.*;
import org.springframework.security.core.userdetails.UserDetails;
import org.springframework.security.core.userdetails.UsernameNotFoundException;
import org.springframework.security.crypto.bcrypt.BCryptPasswordEncoder;

import java.util.*;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.Mockito.*;

class UsersServiceTest {

    @InjectMocks
    private UsersService usersService;

    @Mock
    private UserRepository userRepository;

    @Spy
    private BCryptPasswordEncoder passwordEncoder = new BCryptPasswordEncoder();

    private AutoCloseable closeable;

    private User sampleUser;

    @BeforeEach
    void setUp() {
        closeable = MockitoAnnotations.openMocks(this);
        sampleUser = User.builder()
                .id(UUID.randomUUID())
                .username("John Doe")
                .login("johndoe")
                .password("secret")
                .build();
    }

    @Test
    void testGetUsers() {
        when(userRepository.findAll()).thenReturn(List.of(sampleUser));
        List<User> users = usersService.getUsers();
        assertFalse(users.isEmpty());
        verify(userRepository).findAll();
    }

    @Test
    void testDeleteUserSuccess() {
        when(userRepository.findById(sampleUser.getId())).thenReturn(Optional.of(sampleUser));
        boolean result = usersService.deleteUser(sampleUser.getId().toString());
        assertTrue(result);
        verify(userRepository).deleteById(sampleUser.getId());
    }

    @Test
    void testDeleteUserInvalidUUID() {
        boolean result = usersService.deleteUser("invalid-uuid");
        assertFalse(result);
    }

    @Test
    void testCreateUserSuccess() {
        User userToCreate = User.builder()
                .username("Alice")
                .login("alice123")
                .password("mypassword")
                .build();

        when(userRepository.existsByLogin("alice123")).thenReturn(false);
        usersService.createUser(userToCreate);
        verify(userRepository).save(any(User.class));
    }

    @Test
    void testCreateUserAlreadyExists() {
        when(userRepository.existsByLogin(sampleUser.getLogin())).thenReturn(true);
        assertThrows(IllegalArgumentException.class, () -> usersService.createUser(sampleUser));
    }

    @Test
    void testAuthenticateUserSuccess() {
        String rawPassword = "testpass";
        String encodedPassword = passwordEncoder.encode(rawPassword);

        User user = User.builder()
                .id(UUID.randomUUID())
                .username("User Test")
                .login("testuser")
                .password(encodedPassword)
                .build();

        when(userRepository.findByLogin("testuser")).thenReturn(Optional.of(user));

        assertTrue(usersService.authenticateUser("testuser", rawPassword));
    }

    @Test
    void testAuthenticateUserFail() {
        when(userRepository.findByLogin("unknown")).thenReturn(Optional.empty());
        assertThrows(IllegalArgumentException.class, () -> usersService.authenticateUser("unknown", "123"));
    }

    @Test
    void testUpdateUserSuccess() {
        UUID userId = sampleUser.getId();
        User updated = User.builder()
                .id(userId)
                .username("Updated")
                .login("updatedLogin")
                .password("newpass")
                .build();

        when(userRepository.findById(userId)).thenReturn(Optional.of(sampleUser));

        usersService.updateUser(updated);
        verify(userRepository).save(any(User.class));
    }

    @Test
    void testUpdateUserNotFound() {
        when(userRepository.findById(sampleUser.getId())).thenReturn(Optional.empty());
        assertThrows(IllegalArgumentException.class, () -> usersService.updateUser(sampleUser));
    }

    @Test
    void testGetUserByIdSuccess() {
        when(userRepository.findById(sampleUser.getId())).thenReturn(Optional.of(sampleUser));
        User user = usersService.getUserById(sampleUser.getId().toString());
        assertEquals(sampleUser.getLogin(), user.getLogin());
    }

    @Test
    void testGetUserByIdNotFound() {
        UUID randomId = UUID.randomUUID();
        when(userRepository.findById(randomId)).thenReturn(Optional.empty());
        assertThrows(IllegalArgumentException.class, () -> usersService.getUserById(randomId.toString()));
    }

    @Test
    void testValidateUserSuccess() {
        assertDoesNotThrow(() -> usersService.validateUser(sampleUser));
    }

    @Test
    void testValidateUserNull() {
        assertThrows(IllegalArgumentException.class, () -> usersService.validateUser(null));
    }

    @Test
    void testValidateUserEmptyFields() {
        User invalidUser = new User();
        assertThrows(IllegalArgumentException.class, () -> usersService.validateUser(invalidUser));
    }

    @Test
    void testLoadUserByUsernameSuccess() {
        when(userRepository.findByLogin(sampleUser.getLogin())).thenReturn(Optional.of(sampleUser));
        UserDetails userDetails = usersService.loadUserByUsername(sampleUser.getLogin());
        assertEquals(sampleUser.getLogin(), userDetails.getUsername());
    }

    @Test
    void testLoadUserByUsernameNotFound() {
        when(userRepository.findByLogin("notfound")).thenReturn(Optional.empty());
        assertThrows(UsernameNotFoundException.class, () -> usersService.loadUserByUsername("notfound"));
    }
}
