package jalau.cis.services;

import jalau.cis.models.User;
import jalau.cis.repositories.UserRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.security.core.userdetails.UserDetails;
import org.springframework.security.core.userdetails.UserDetailsService;
import org.springframework.security.core.userdetails.UsernameNotFoundException;
import org.springframework.security.crypto.bcrypt.BCryptPasswordEncoder;
import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.stereotype.Service;


import java.util.List;
import java.util.Optional;
import java.util.UUID;

@Service
public class UsersService implements UserDetailsService {



    @Autowired
    private UserRepository userRepository;

    private final PasswordEncoder passwordEncoder = new BCryptPasswordEncoder();

    //List<User> getUsers()  throws Exception;
    public List<User> getUsers() {
        return userRepository.findAll(); // Sempre retorna uma lista (vazia ou não)
    }


    //int deleteUser(String id) throws Exception;
    public boolean deleteUser(String id) {
        try {
            UUID uuid = UUID.fromString(id);
            Optional<User> user = userRepository.findById(uuid);
            if (user.isPresent()) {
                userRepository.deleteById(uuid);
                return true;
            }
        } catch (IllegalArgumentException e) {
            System.err.println("Invalid UUID: " + id);
        }
        return false;
    }


    //void createUser(User user)  throws Exception;
    public void createUser(User user) {
        validateUser(user);

        if (userRepository.existsByLogin(user.getLogin())) {
            throw new IllegalArgumentException("User with this login already exists");
        }

        user.setPassword(passwordEncoder.encode(user.getPassword()));
        userRepository.save(user);
    }

    //authenticate
    public boolean authenticateUser(String login, String password) {
        User user = userRepository.findByLogin(login)
                .orElseThrow(() -> new IllegalArgumentException("Invalid login or password"));

        return passwordEncoder.matches(password, user.getPassword());
    }

    // void updateUser(User user)  throws Exception;
    public void updateUser(User userUpdated) {
        validateUser(userUpdated);

        User userOutdated = userRepository.findById(userUpdated.getId())
                .orElseThrow(() -> new IllegalArgumentException("User not found"));

        userOutdated.setUsername(userUpdated.getUsername());
        userOutdated.setLogin(userUpdated.getLogin());
        userOutdated.setPassword(userUpdated.getPassword());

        userRepository.save(userOutdated);
    }

    public User getUserById(String id) {
        UUID userId = UUID.fromString(id);

        return userRepository.findById(userId)
                .orElseThrow(() -> new IllegalArgumentException("User with this ID does not exist"));
    }

    public List<User> getAllUsers() {
        return userRepository.findAll();
    }

    public void validateUser(User user) {
        if (user == null) {
            throw new IllegalArgumentException("User cannot be null");
        }

        if (isNullOrEmpty(user.getUsername())) {
            throw new IllegalArgumentException("Name cannot be null or empty");
        }

        if (isNullOrEmpty(user.getLogin())) {
            throw new IllegalArgumentException("Login cannot be null or empty");
        }

        if (isNullOrEmpty(user.getPassword())) {
            throw new IllegalArgumentException("Password cannot be null or empty");
        }
    }

    private boolean isNullOrEmpty(String value) {
        return value == null || value.trim().isEmpty();
    }

    @Override
    public UserDetails loadUserByUsername(String login) throws UsernameNotFoundException {
        User user = userRepository.findByLogin(login)
                .orElseThrow(() -> new UsernameNotFoundException("Usuário não encontrado: " + login));

        return org.springframework.security.core.userdetails.User
                .withUsername(user.getLogin())
                .password(user.getPassword())
                .authorities("USER")
                .build();
    }

}
