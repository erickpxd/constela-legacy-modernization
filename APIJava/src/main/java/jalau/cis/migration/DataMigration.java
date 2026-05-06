package jalau.cis.migration;

import jalau.cis.models.User;
import jalau.cis.models.UserMongo;
import jalau.cis.services.UsersMongoService;
import jalau.cis.services.UsersService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.CommandLineRunner;
import org.springframework.stereotype.Component;

import java.util.List;

@Component
public class DataMigration implements CommandLineRunner {

    @Autowired
    private UsersMongoService usersMongoService;

    @Autowired
    private UsersService usersService;

    @Override
    public void run(String... args) throws Exception {

        List<User> usersMySQL = usersService.getAllUsers();

        for (User user : usersMySQL) {
            UserMongo userMongo = convertUserMySQLToUserMongo(user);
            usersMongoService.addUserToMongo(userMongo);
        }

        System.out.println("Users successfully migrated to MongoDB");
    }

    private UserMongo convertUserMySQLToUserMongo(User user) {
        return new UserMongo(user.getId().toString(),user.getUsername(),user.getLogin(),user.getPassword());
    }
}
