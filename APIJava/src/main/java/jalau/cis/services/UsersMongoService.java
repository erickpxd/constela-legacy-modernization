package jalau.cis.services;

import jalau.cis.models.UserMongo;
import jalau.cis.repositories.UserMongoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

@Service
public class UsersMongoService {

    @Autowired
    private UserMongoRepository userMongoRepository;

    public void addUserToMongo(UserMongo userMongo) {
        if (userMongoRepository.existsByLogin(userMongo.getLogin())) {
            return;
        }

        userMongoRepository.save(userMongo);
    }
}
